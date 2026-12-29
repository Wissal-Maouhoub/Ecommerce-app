using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Pages_Shop
{
    public class IndexModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly CartService _cart;
         
         //une injection de dépendances par constructeur 
         //ECommerceContext context et CartService cart sont des dépendances de la classe, c'est-à-dire des objets dont elle a besoin pour fonctionner. Elle ne les crée pas elle-même : elle les reçoit, et c'est ASP.NET qui les lui donne.
        public IndexModel(ECommerceContext context, CartService cart)
        {
            _context = context;
            _cart = cart;
        }

        public IList<Product> Products { get; set; } = new List<Product>();

        [BindProperty(SupportsGet = true)]//[BindProperty] : ASP.NET copie automatiquement une valeur reçue dans cette propriété.
        public string? SearchName { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchName))
                query = query.Where(p => p.Name!.Contains(SearchName));

            Products = await query.ToListAsync();
        }

        // On appelle la fonction OnPostAddToCartAsync lorsque l'utilisateur clique sur Ajouter au panier,
        // car dans la vue on utilise : <form method="post" asp-page-handler="AddToCart">

        public async Task<IActionResult> OnPostAddToCartAsync(int id)
        {
            var error = await _cart.AddAsync(id);//_cart.AddAsync(id) démarre le travail (lire le cookie, interroger la base pour le stock...) et renvoie tout de suite un Task<string?>.

            if (error != null)
                TempData["Error"] = error;
            else
                TempData["Message"] = "Produit ajouté au panier.";

            return RedirectToPage(new { SearchName });
        }
    }
}

// return RedirectToPage(new { SearchName }) =>
// Après le POST, je redirige vers la même page en conservant le
// filtre de recherche, pour éviter le double envoi du formulaire et ne pas perdre le contexte de l'utilisateur.
/*
« Quand on clique, ASP.NET appelle cette méthode avec l'id du produit. Elle ne contient aucune logique de panier : elle délègue à CartService.AddAsync. Ce service renvoie null si tout va bien, ou un message d'erreur, par exemple "stock insuffisant". Je prépare alors un message TempData pour la notification, puis je redirige vers la même page, en gardant le filtre de recherche. La redirection évite le double ajout si l'utilisateur rafraîchit (principe POST-Redirect-GET). »
*/