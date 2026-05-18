using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class RatingRepository : BaseRepository<Rating>, IRatingRepository
    {
        public RatingRepository(DBContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Rating>> GetByBookIdAsync(int bookId)
        {
            return await _dbSet.Where(r => r.BookId == bookId).ToListAsync();
        }

        public async Task<Rating?> GetByUserAndBookAsync(int userId, int bookId)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.UserId == userId && r.BookId == bookId);
        }

        public async Task<(IEnumerable<Rating> Items, int TotalCount)> GetFilteredAsync(
            List<int>? userIds, List<int>? bookIds, int? minScore, int? maxScore,
            int pageNumber, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (userIds != null && userIds.Any())
            {
                query = query.Where(r => userIds.Contains(r.UserId));
            }
            if (bookIds != null && bookIds.Any())
            {
                query = query.Where(r => bookIds.Contains(r.BookId));
            }
            if (minScore != null)
            {
                query = query.Where(r => r.Score >= minScore);
            }
            if (maxScore != null)
            {
                query = query.Where(r => r.Score <= maxScore);
            }

            var totalCount = await query.CountAsync();

            var ratings = await query
                .OrderByDescending(r => r.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (ratings, totalCount);
        }
    }
}