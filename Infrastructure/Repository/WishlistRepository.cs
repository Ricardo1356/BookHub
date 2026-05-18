using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class WishlistRepository : BaseRepository<Wishlist>, IWishlistRepository
    {
        public WishlistRepository(DBContext context) : base(context)
        {
        }

        public async Task<Wishlist?> GetByUserIdAsync(int userId)
        {
            return await _dbSet.Include(w => w.Items).FirstOrDefaultAsync(w => w.UserId == userId);
        }

        public async Task<List<Wishlist>> GetAllByUserIdAsync(int userId)
        {
            return await _dbSet.Include(w => w.Items).Where(w => w.UserId == userId).ToListAsync();
        }

        public async Task<Wishlist?> GetByIdWithItemsAsync(int id)
        {
            return await _dbSet.Include(w => w.Items).FirstOrDefaultAsync(w => w.Id == id);
        }

        public override async Task DeleteAsync(int id)
        {
            var wishlist = await _dbSet.Include(w => w.Items).FirstOrDefaultAsync(w => w.Id == id);
            if (wishlist != null)
            {
                _context.WishlistItems.RemoveRange(wishlist.Items);
                _dbSet.Remove(wishlist);
                await _context.SaveChangesAsync();
            }
        }
    }
}