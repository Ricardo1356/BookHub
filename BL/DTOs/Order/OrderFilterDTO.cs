using DAL.Enums;

namespace BL.DTOs.Order
{
    public class OrderFilterDTO
    {
        public List<int>? UserIds { get; set; }
        public List<OrderStatus>? Statuses { get; set; }
        public List<PaymentStatus>? PaymentStatuses { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
