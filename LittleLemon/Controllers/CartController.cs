using LittleLemon.Data;
using LittleLemon.Helpers;
using LittleLemon.Models;
using Microsoft.AspNetCore.Mvc;

namespace LittleLemon.Controllers
{
    public class CartController : Controller
    {
        private readonly FileRepository _repo;

        public CartController()
        {
            _repo = new FileRepository();
        }

        // GET: /Cart
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(Guid id, int quantity)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();
            var product = _repo.GetProducts().FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                var existing = cart.FirstOrDefault(c => c.ProductId == id);
                if (existing != null)
                    existing.Quantity += quantity;
                else
                    cart.Add(new CartItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = quantity,
                        ImageUrl = product.ImageUrl
                    });

                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }

            TempData["Message"] = "Item added to cart!";
            return RedirectToAction("Index", "Home");
        }

        // Clear cart (GET is fine for demo; consider POST for production)
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("Cart");
            TempData["Message"] = "Cart cleared.";
            return RedirectToAction("Index");
        }
    }
}
