using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Pages_Products
{
    public class EditModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly IWebHostEnvironment _env;

        public EditModel(ECommerceContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            Product = product;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var ext = "";
            if (ImageFile != null)
            {
                ext = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowed.Contains(ext))
                    ModelState.AddModelError("ImageFile", "Formats acceptés : jpg, jpeg, png, webp.");
                else if (ImageFile.Length > 2 * 1024 * 1024)
                    ModelState.AddModelError("ImageFile", "L'image ne doit pas dépasser 2 Mo.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (ImageFile != null)
            {
                var folder = Path.Combine(_env.WebRootPath, "images", "products");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid() + ext;
                using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                // Supprimer l'ancienne image du disque
                if (!string.IsNullOrEmpty(Product.ImagePath))
                {
                    var oldFile = Path.Combine(_env.WebRootPath,
                        Product.ImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(oldFile))
                        System.IO.File.Delete(oldFile);
                }

                Product.ImagePath = "/images/products/" + fileName;
            }

            _context.Attach(Product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(e => e.Id == Product.Id))
                    return NotFound();
                throw;
            }

            TempData["Message"] = $"« {Product.Name} » a été modifié.";
            return RedirectToPage("./Index");
        }
    }
}