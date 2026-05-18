namespace WebMVC.Models
{
    public class CartItem
    {
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string? CoverImageUrl { get; set; }
        
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
