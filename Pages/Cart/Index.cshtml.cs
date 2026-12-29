using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Pages_Cart
{
    public class IndexModel : PageModel
    {
        private readonly CartService _cart;

        public IndexModel(CartService cart)
        {
            _cart = cart;
        }

        public List<CartItem> Items { get; set; } = new();//la liste des ligne du panier vide au depart remplit par ongetasync

        // Total additionne les totaux de chaque ligne (Sum est une méthode LINQ) elle additionne le total de chaque ligne (prix*quantite) le total est calcule a chaque lecture 
        public decimal Total => Items.Sum(i => i.Total);

        // Charge le panier depuis le cookie pour l'afficher s execute a chaque GET de/cart
        public async Task OnGetAsync() 
        {
            Items = await _cart.GetItemsAsync();
        }

        public async Task<IActionResult> OnPostUpdateAsync(int id, int quantity)
        {
            var error = await _cart.UpdateAsync(id, quantity);

            if (error != null)
                TempData["Error"] = error;
            else
                TempData["Message"] = "Panier mis à jour.";

            return RedirectToPage();
        }

        public IActionResult OnPostRemove(int id)
        {
            _cart.Remove(id);
            TempData["Message"] = "Produit retiré du panier.";
            return RedirectToPage();
        }

        public IActionResult OnPostClear()
        {
            _cart.Clear();
            TempData["Message"] = "Le panier a été vidé.";
            return RedirectToPage();
        }
    }
}
/*
OnGetAsync charge les lignes du panier pour l'affichage. Les trois handlers POST correspondent aux boutons "OK", "Retirer" et "Vider". Ils suivent tous le même schéma : appeler le service, préparer un message TempData, rediriger. Le total est calculé avec Items.Sum(...), une méthode LINQ. La page ne contient aucune règle métier : tout est dans le service. »
*/