using BL.DTOs.GiftCardCoupon;

namespace BL.DTOs.GiftCard
{
    public class GiftCardCreateDTO
    {
        public required string Name { get; set; }
        public decimal Amount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public List<GiftCardCouponCreateDTO> Coupons { get; set; } = new List<GiftCardCouponCreateDTO>();
    }
}
