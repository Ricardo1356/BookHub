using BL.DTOs.OrderItem;
using DAL.Enums;

namespace BL.DTOs.Order
{
    public class OrderCreateDTO
    {
        public int UserId { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public List<OrderItemCreateDTO> Items { get; set; } = new List<OrderItemCreateDTO>();
        public string? GiftCardCouponCode { get; set; }
    }
}
