using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IGiftCardCouponRepository : IRepository<GiftCardCoupon>
    {
        Task<GiftCardCoupon?> GetByCodeAsync(string code);
        Task<IEnumerable<GiftCardCoupon>> GetByGiftCardIdAsync(int giftCardId);
    }
}
