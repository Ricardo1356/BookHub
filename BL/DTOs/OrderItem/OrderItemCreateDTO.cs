namespace BL.DTOs.OrderItem
{
    public class OrderItemCreateDTO
    {
        public int BookId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
