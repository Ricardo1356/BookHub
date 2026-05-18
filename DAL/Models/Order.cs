using DAL.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Order : BaseEntity
    {
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        
        [ForeignKey(nameof(GiftCardCoupon))]
        public int? GiftCardCouponId { get; set; }
        public virtual GiftCardCoupon? GiftCardCoupon { get; set; }
    }
}