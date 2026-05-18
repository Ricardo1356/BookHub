using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class AuditBookRepository : BaseRepository<AuditBook>, IAuditBookRepository
    {
        public AuditBookRepository(DBContext context) : base(context)
        {
        }
        
        public async Task<AuditBook> GetOrCreateByBookIdAsync(int bookId)
        {
            var audit = await _dbSet
                .Include(a => a.Book)
                .Include(a => a.Editor)
                .FirstOrDefaultAsync(a => a.BookId == bookId);

            if (audit == null)
            {
                audit = new AuditBook
                {
                    BookId = bookId,
                    EditCount = 0
                };
                await _dbSet.AddAsync(audit);
                await _context.SaveChangesAsync();
            }

            return audit;
        }
    }
}
