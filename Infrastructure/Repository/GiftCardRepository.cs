using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class GiftCardRepository : BaseRepository<GiftCard>, IGiftCardRepository
    {
        public GiftCardRepository(DBContext context) : base(context) { }

        public async Task<GiftCard?> GetByIdWithCouponsAsync(int id)
        {
            return await _dbSet.Include(g => g.Coupons).FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<bool> ExistsAsync(string name)
        {
            return await _dbSet.AnyAsync(g => g.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> ExistsAsync(int id, string name)
        {
            return await _dbSet.AnyAsync(g => g.Id != id && g.Name.ToLower() == name.ToLower());
        }

        public async Task<(IEnumerable<GiftCard> Items, int TotalCount)> GetFilteredAsync(
            string? name,
            DateTime? validFrom,
            DateTime? validTo,
            int pageNumber,
            int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(g => g.Name.Contains(name));
            }

            if (validFrom.HasValue)
            {
                query = query.Where(g => g.ValidFrom >= validFrom.Value);
            }

            if (validTo.HasValue)
            {
                query = query.Where(g => g.ValidTo <= validTo.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
