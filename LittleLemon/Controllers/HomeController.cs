using Microsoft.AspNetCore.Mvc;
using LittleLemon.Data;
using LittleLemon.Models;
using LittleLemon.Helpers;

namespace LittleLemon.Controllers
{
    public class HomeController : Controller
    {
        private readonly FileRepository _repo;

        public HomeController()
        {
            // Path to the Data folder for saving files
            _repo = new FileRepository();
        }

        public IActionResult Index()
        {
            var products = _repo.GetProducts() ?? new List<Product>();

            // Group products by category for display
            var snacks = products.Where(p => p.Category == "snacks").ToList();
            var mains = products.Where(p => p.Category == "mains").ToList();

            ViewBag.Snacks = snacks;
            ViewBag.Mains = mains;

            return View(products);
        }

        public IActionResult Details(Guid id)
        {
            var products = _repo.GetProducts() ?? new List<Product>();

            // Find the product that matches the given ID
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                // Handle if the ID doesn’t exist
                return NotFound();
            }

            // Pass the product as the model to the Details view
            return View(product);
        }

        public IActionResult Cart()
        {
            // Retrieve cart items from session
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            return View(cart);
        }
    }
}
