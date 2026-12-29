using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Pages_Products
{
    public class IndexModel : PageModel
    //PageModel est la classe de base de toutes les pages Razor. Elle apporte HttpContext, ModelState, RedirectToPage(), Page(), TempData, etc. Par convention, le nom est NomDeLaPage + Model.
    {
        private readonly ECommerceContext _context;
/*
Le constructeur demande un ECommerceContext.
 Tu ne l'appelles jamais toi-même : 
 à chaque requête vers /Products, ASP.NET crée un IndexModel 
 et lui donne le contexte qu'il a enregistré dans Program.cs 
 (AddDbContext). C'est l'injection de dépendances par constructeur. 
 Le constructeur copie ensuite le contexte dans le champ _context, pour s'en servir dans toutes les méthodes.
*/
        public IndexModel(ECommerceContext context)
        {
            _context = context;
        }

        public IList<Product> Product { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? SearchName { get; set; }
        /*
        Quand tu tapes "lap" et cliques sur Filtrer, le navigateur ouvre /Products?SearchName=lap. ASP.NET lit SearchName=lap dans l'adresse et met "lap" dans cette propriété avant d'exécuter OnGetAsync. Le nom du champ du formulaire (asp-for="SearchName") et celui de la propriété doivent donc correspondre.
        */

        public async Task OnGetAsync()
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchName))
                query = query.Where(p => p.Name!.Contains(SearchName));

            Product = await query.ToListAsync();
        }
    }
}
/*
ToListAsync() exécute le SQL et transforme les lignes en objets Product, dans une liste.
await libère le serveur pendant que la base répond.
Le résultat est mis dans Product, que la vue va afficher.

1. Tu ouvres /Products?SearchName=lap
2. ASP.NET crée IndexModel et lui injecte ECommerceContext
3. [BindProperty] met "lap" dans SearchName
4. OnGetAsync() s'exécute :
      a) prépare la requête       (AsQueryable)
      b) ajoute le filtre         (Where)
      c) exécute le SELECT        (ToListAsync)
      d) remplit la propriété Product
5. Index.cshtml parcourt Model.Product et génère le HTML
6. Le navigateur reçoit la page avec les cartes
*/