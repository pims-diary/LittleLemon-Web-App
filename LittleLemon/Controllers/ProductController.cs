using LittleLemon.Data;
using LittleLemon.Models;
using Microsoft.AspNetCore.Mvc;

namespace LittleLemon.Controllers
{
    public class ProductController : Controller
    {
        private readonly FileRepository _repo;
        private readonly IWebHostEnvironment _env;

        public ProductController(IWebHostEnvironment env)
        {
            _repo = new FileRepository();
            _env = env;
        }

        // List all products
        public IActionResult Index()
        {
            var products = _repo.GetProducts();
            return View(products);
        }

        // Show Create form
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Product());
        }

        // Handle Create form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
                return View(product);

            var products = _repo.GetProducts();

            product.Id = Guid.NewGuid();

            // Handle image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                string savePath = Path.Combine(_env.WebRootPath, "images", fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                product.ImageUrl = "/images/" + fileName;
            }

            products.Add(product);
            _repo.SaveProducts(products);

            TempData["Message"] = "Product added successfully!";
            return RedirectToAction("Index");
        }

        // Show Edit form
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var product = _repo.GetProducts().FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View("Create", product);
        }

        // Handle Edit form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product product, IFormFile? imageFile)
        {
            var products = _repo.GetProducts();
            var existing = products.FirstOrDefault(p => p.Id == product.Id);

            if (existing == null)
                return NotFound();

            // Update values
            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Description = product.Description;
            existing.Price = product.Price;

            // If a new image is uploaded, replace it
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                string savePath = Path.Combine(_env.WebRootPath, "images", fileName);

                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                existing.ImageUrl = "/images/" + fileName;
            }

            _repo.SaveProducts(products);

            TempData["Message"] = "Product updated successfully!";
            return RedirectToAction("Index");
        }

        // Handle Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var products = _repo.GetProducts();
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                products.Remove(product);
                _repo.SaveProducts(products);
                TempData["Message"] = "Product deleted successfully!";
            }

            return RedirectToAction("Index");
        }
    }
}
