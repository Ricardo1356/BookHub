namespace BL.DTOs.OrderItem
{
    public class OrderItemDTO
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
