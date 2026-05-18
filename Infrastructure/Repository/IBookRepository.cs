using DAL.Enums;
using DAL.Models;

namespace Infrastructure.Repository
{

    public interface IBookRepository : IRepository<Book>
    {
        Task<(IEnumerable<Book> Items, int TotalCount)> GetFilteredAsync(
            List<int>? publisherIds,
            List<int>? authorIds,
            List<int>? genreIds,
            string? search,
            int pageNumber,
            int pageSize);
        Task DeleteBook(Book book);
    }
}
