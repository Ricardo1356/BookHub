namespace BL.DTOs.GiftCardCoupon
{
    public class GiftCardCouponDTO
    {
        public int Id { get; set; }
        public required string Code { get; set; }
        public bool IsUsed { get; set; }
        public int? OrderId { get; set; }
    }
}
