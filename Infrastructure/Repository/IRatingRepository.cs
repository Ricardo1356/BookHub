using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IRatingRepository : IRepository<Rating>
    {
        Task<IEnumerable<Rating>> GetByBookIdAsync(int bookId);
        Task<Rating?> GetByUserAndBookAsync(int userId, int bookId);
        Task<(IEnumerable<Rating> Items, int TotalCount)> GetFilteredAsync(
            List<int>? userIds,
            List<int>? bookIds,
            int? minScore,
            int? maxScore,
            int pageNumber,
            int pageSize);
    }
}