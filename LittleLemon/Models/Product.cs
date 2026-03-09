using System.ComponentModel.DataAnnotations;

namespace LittleLemon.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; } = "";

        public string Category { get; set; } = ""; // "snacks" or "mains"

        public string Description { get; set; } = "";

        [Required]
        public decimal Price { get; set; }

        // For demo keep images in wwwroot/images and store relative path
        public string ImageUrl { get; set; } = "/images/placeholder.png";
    }
}

