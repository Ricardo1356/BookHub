using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class GiftCardCouponRepository : BaseRepository<GiftCardCoupon>, IGiftCardCouponRepository
    {
        public GiftCardCouponRepository(DBContext context) : base(context) { }

        public async Task<GiftCardCoupon?> GetByCodeAsync(string code)
        {
            return await _dbSet
                .Include(c => c.GiftCard)
                .FirstOrDefaultAsync(c => c.Code == code);
        }

        public async Task<IEnumerable<GiftCardCoupon>> GetByGiftCardIdAsync(int giftCardId)
        {
            return await _dbSet.Where(c => c.GiftCardId == giftCardId).ToListAsync();
        }
    }
}
