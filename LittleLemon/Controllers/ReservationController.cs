using LittleLemon.Data;
using LittleLemon.Models;
using LittleLemon.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace LittleLemon.Controllers
{
    public class ReservationController : Controller
    {
        private readonly FileRepository _repo;

        public ReservationController()
        {
            _repo = new FileRepository();
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Retrieve cart from session
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            // Pass cart to view via ViewBag
            ViewBag.CartItems = cart;

            // Render empty reservation form
            return View(new Reservation());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Reservation reservation, int numberOfGuests)
        {
            // Retrieve cart from session again
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") ?? new List<CartItem>();

            try
            {
                if (ModelState.IsValid)
                {
                    reservation.Items = cart; // attach cart to reservation
                    reservation.Notes = $"Guests: {numberOfGuests}";

                    // Try saving to file
                    var reservations = _repo.GetReservations() ?? new List<Reservation>();
                    reservations.Add(reservation);
                    _repo.SaveReservations(reservations);

                    // Clear cart
                    HttpContext.Session.Remove("Cart");

                    TempData["Message"] = "✅ Reservation confirmed successfully!";
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.CartItems = cart;
                TempData["Error"] = "⚠️ Please fill in all required fields correctly.";
                return View(reservation);
            }
            catch (Exception ex)
            {
                // Log exception (optional)
                Console.WriteLine($"[ERROR] Failed to save reservation: {ex.Message}");

                // Show friendly error to user
                TempData["Error"] = "❌ An error occurred while processing your reservation. Please try again later.";

                // You can either return the same view or redirect to a shared Error page
                ViewBag.CartItems = cart;
                return View(reservation);
            }
        }

    }
}
