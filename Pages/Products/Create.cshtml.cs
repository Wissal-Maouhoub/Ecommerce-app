using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Pages_Products
{
    public class CreateModel : PageModel
    {
        private readonly ECommerceContext _context;
        private readonly IWebHostEnvironment _env;

        public CreateModel(ECommerceContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Product Product { get; set; } = default!;

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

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
                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await ImageFile.CopyToAsync(stream);

                Product.ImagePath = "/images/products/" + fileName;
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"« {Product.Name} » a été créé.";
            return RedirectToPage("./Index");
        }
    }
}