using BL.DTOs.GiftCardCoupon;

namespace BL.DTOs.GiftCard
{
    public class GiftCardDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Amount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public List<GiftCardCouponDTO> Coupons { get; set; } = new List<GiftCardCouponDTO>();
    }
}
