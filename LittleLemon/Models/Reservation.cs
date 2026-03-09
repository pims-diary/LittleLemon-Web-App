using System.ComponentModel.DataAnnotations;

namespace LittleLemon.Models
{
    public class Reservation
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public String CustomerName { get; set; }

        [Required]
        public DateTime ReservationDateTime { get; set; }

        // Simple snapshot of cart items
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        public string Notes { get; set; } = "";
    }
}
