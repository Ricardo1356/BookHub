using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class GiftCard : BaseEntity
    {
        public required string Name { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }

        public virtual ICollection<GiftCardCoupon> Coupons { get; set; } = new List<GiftCardCoupon>();
    }
}
