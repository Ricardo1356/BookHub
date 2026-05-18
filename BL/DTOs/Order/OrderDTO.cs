using BL.DTOs.OrderItem;
using DAL.Enums;

namespace BL.DTOs.Order
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public List<OrderItemDTO> Items { get; set; } = new List<OrderItemDTO>();
        public int? GiftCardCouponId { get; set; }
        public string? GiftCardCouponCode { get; set; }
        public decimal? GiftCardDiscount { get; set; }
    }
}
