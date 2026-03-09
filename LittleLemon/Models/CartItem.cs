namespace LittleLemon.Models
{
    public class CartItem
    {
        public Guid ProductId { get; set; }
        public Product Product { get; set; }
        public string ProductName { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = "/images/placeholder.png";
    }
}

