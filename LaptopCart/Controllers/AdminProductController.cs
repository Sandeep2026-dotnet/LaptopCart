using LaptopCart.Data;
using LaptopCart.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace LaptopCart.Controllers
{
    public class AdminProductController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (product.ImageFile != null && product.ImageFile.Length > 0)
            {
                // Get the wwwroot path
                string wwwRootPath = _webHostEnvironment.WebRootPath;

                // Get original file name without extension
                string originalFileName = Path.GetFileNameWithoutExtension(product.ImageFile.FileName)
                                              .Replace(" ", "_");

                // Get file extension
                string extension = Path.GetExtension(product.ImageFile.FileName);

                // Generate unique file name
                string uniqueFileName = $"{originalFileName}_{Guid.NewGuid():N}{extension}";

                // Create images folder if it doesn't exist
                string imagesFolder = Path.Combine(wwwRootPath, "images");

                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Full path to save image
                string filePath = Path.Combine(imagesFolder, uniqueFileName);

                // Save image
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await product.ImageFile.CopyToAsync(stream);
                }

                // Save image path in database
                product.ImagePath = "/images/" + uniqueFileName;

                // Verify image exists (optional)
                string confirmPath = Path.Combine(wwwRootPath, product.ImagePath.TrimStart('/'));

                if (!System.IO.File.Exists(confirmPath))
                {
                    throw new FileNotFoundException("Image was not saved correctly.", confirmPath);
                }
            }

            // Save product to database
            
            if(ModelState.IsValid){
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            } else {
                return View(product);
            }

           
         }



    }
}
