using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Pages_Products
{
    public class DeleteModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly IWebHostEnvironment _env;

        public DeleteModel(ECommerceContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            Product = product;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // Supprimer aussi le fichier image du disque
                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    var file = Path.Combine(_env.WebRootPath,
                        product.ImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(file))
                        System.IO.File.Delete(file);
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Message"] = $"« {product.Name} » a été supprimé.";
            }

            return RedirectToPage("./Index");
        }
    }
}