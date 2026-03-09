using LittleLemon.Data;
using LittleLemon.Models;
using Microsoft.AspNetCore.Mvc;

namespace LittleLemon.Controllers
{
    public class CustomerController : Controller
    {
        private readonly FileRepository _repo;

        public CustomerController()
        {
            _repo = new FileRepository();
        }

        // Display all reservations
        public IActionResult Index()
        {
            var reservations = _repo.GetReservations() ?? new List<Reservation>();
            return View(reservations);
        }

        // GET: Edit reservation
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var reservations = _repo.GetReservations() ?? new List<Reservation>();
            var reservation = reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null)
                return NotFound();

            return View(reservation);
        }

        // POST: Edit reservation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Reservation updated)
        {
            var reservations = _repo.GetReservations() ?? new List<Reservation>();
            var existing = reservations.FirstOrDefault(r => r.Id == updated.Id);

            if (existing != null)
            {
                existing.CustomerName = updated.CustomerName;
                existing.ReservationDateTime = updated.ReservationDateTime;
                existing.Notes = updated.Notes;
                _repo.SaveReservations(reservations);
            }

            TempData["Message"] = "Reservation updated successfully!";
            return RedirectToAction("Index");
        }

        // Delete reservation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var reservations = _repo.GetReservations() ?? new List<Reservation>();
            var reservation = reservations.FirstOrDefault(r => r.Id == id);

            if (reservation != null)
            {
                reservations.Remove(reservation);
                _repo.SaveReservations(reservations);
                TempData["Message"] = "Reservation deleted successfully!";
            }

            return RedirectToAction("Index");
        }
    }
}
