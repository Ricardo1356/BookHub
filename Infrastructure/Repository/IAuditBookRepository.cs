using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IAuditBookRepository : IRepository<AuditBook>
    {
        Task<AuditBook> GetOrCreateByBookIdAsync(int bookId);
    }
}
