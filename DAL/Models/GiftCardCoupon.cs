using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class GiftCardCoupon : BaseEntity
    {
        [ForeignKey(nameof(GiftCard))]
        public int GiftCardId { get; set; }
        public virtual GiftCard GiftCard { get; set; }

        [Required]
        public required string Code { get; set; }

        public bool IsUsed { get; set; } = false;

        [ForeignKey(nameof(Order))]
        public int? OrderId { get; set; }
        public virtual Order? Order { get; set; }
    }
}
