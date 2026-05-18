using DAL.Enums;

namespace BL.DTOs.Order
{
    public class OrderUpdateDTO
    {
        public OrderStatus? Status { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
    }
}
