using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Services;

public class CartService
{
    private const string CookieName = "Cart";
    private readonly ECommerceContext _context; // la base de données
    private readonly IHttpContextAccessor _http;  // l'accès aux cookies

    /*« Le service a besoin de la base pour lire les produits, et de IHttpContextAccessor pour lire et écrire les cookies, parce qu'une classe qui n'est pas une page n'a pas directement accès à la requête. »*/

    public CartService(ECommerceContext context, IHttpContextAccessor http)
    {
        _context = context;
        _http = http;
    }

    // Lire le cookie : clé = id du produit, valeur = quantité
    private Dictionary<int, int> Read()//Rôle : transformer le cookie (du texte) en dictionnaire C# utilisable.
    {
        var json = _http.HttpContext!.Request.Cookies[CookieName]; //request.cookies continet les cookies que le naviagateur vient d envoyer
        if (string.IsNullOrEmpty(json)) return new();
        try { return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new(); } //deserialize=>convertit texte json en objet c #
        catch (JsonException) { return new(); }
    }       

    /*« Je lis le cookie Cart envoyé par le navigateur et je le convertit du JSON en dictionnaire : clé = id du produit, valeur = quantité. Si le cookie n'existe pas, ou s'il est corrompu, le panier est vide. »*/

    // Écrire le cookie
    private void Save(Dictionary<int, int> cart)
    { //apend ajoute un cookies  a la reponse avec trois information =lenon la valeur et les options 
        _http.HttpContext!.Response.Cookies.Append(CookieName, JsonSerializer.Serialize(cart),//reponse.cookies=sert a demarer au navigatier de stocker ou  supprimer un cookies 
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30), // c'est ça qui le rend persistant
                HttpOnly = true,
                IsEssential = true, //Envoyé même sans consentement aux cookies
                SameSite = SameSiteMode.Lax
            });
    }

    /*« Je convertis le dictionnaire en JSON et je demande au navigateur de le stocker. Expires à 30 jours est ce qui le rend persistant. Sans lui, il disparaîtrait à la fermeture du navigateur. HttpOnly interdit au JavaScript de le lire. »*/

    // Construit les lignes du panier : cookie (id + quantité) + base (nom, prix, image, stock)
    public async Task<List<CartItem>> GetItemsAsync()
    {
        var cart = Read();
        var ids = cart.Keys.ToList();//on mets seulement les ids dans une listes
        var products = await _context.Products.Where(p => ids.Contains(p.Id)).ToListAsync();//Charger tous les produits en une seule requête

        return products
            .Select(p => new CartItem//transformer chaque produit en cartItem 
            {
                ProductId = p.Id,
                Name = p.Name ?? "",
                Price = p.Price,
                ImagePath = p.ImagePath,
                Quantity = Math.Min(cart[p.Id], p.Stock)   // plafonné au stock
            })
            .Where(i => i.Quantity > 0)
            .ToList();
    }
    /*« Le cookie ne contient que des identifiants et des quantités.
     Pour afficher, je relis les produits en base avec une seule requête LINQ : 
     Contains devient un WHERE Id IN (...) en SQL. Le prix et le nom viennent donc toujours de la base,
      et le client ne peut pas falsifier un prix. La quantité est plafonnée au stock. Un produit supprimé par l'admin disparaît du panier tout seul. »*/

    public async Task<string?> AddAsync(int id)
    {
        var quantity = Read().GetValueOrDefault(id);//cette methode cherche l id dans dictionnaire si la cle existe elle renvoie sa quantite ,si la cle n existe pas elle rencoie la valeur 0
        return await UpdateAsync(id, quantity + 1);
    }/*Pour ajouter, je prends la quantité actuelle et j'ajoute 1, puis je réutilise UpdateAsync pour ne pas dupliquer les règles.*/

    // Retourne un message d'erreur, ou null si tout va bien
    public async Task<string?> UpdateAsync(int id, int quantity)
    {
        if (quantity <= 0) { Remove(id); return null; }

        var product = await _context.Products.FindAsync(id);//findasyn=>une méthode d'Entity Framework
        if (product == null) return "Produit introuvable.";
        if (quantity > product.Stock) return $"Stock disponible : {product.Stock}.";

        var cart = Read();
        cart[id] = quantity;
        Save(cart);
        return null;
    }
    /*« Une quantité nulle supprime la ligne. Sinon je vérifie dans la base que le produit existe et que le stock suffit. Si c'est bon, j'enregistre dans le cookie. »*/

    public void Remove(int id)
    {
        var cart = Read();
        cart.Remove(id);
        Save(cart);
    }
    //Remove retire un produit du dictionnaire

    public void Clear() => _http.HttpContext!.Response.Cookies.Delete(CookieName);//Clear supprime le cookie

    // Nombre d'articles pour le badge (on ignore les valeurs invalides)
    public int Count() => Read().Values.Where(q => q > 0).Sum();
}

//.HttpContext donne accès à la requête en cours.
//La méthode est public : elle est appelée depuis la page Cart (OnPostClear), alors que Read et Save sont private.