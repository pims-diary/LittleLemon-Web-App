using System.ComponentModel.DataAnnotations;

namespace LittleLemon.Models
{
    public class Customer
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; } = "";

        [Required, Phone]
        public string Mobile { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";
    }
}
