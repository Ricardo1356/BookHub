using DAL.Data;
using DAL.Enums;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        public BookRepository(DBContext context) : base(context)
        {
        }

        public override async Task<Book?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(b => b.Audit!)
                .ThenInclude(a => a.Editor)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public override async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _dbSet
                .Include(b => b.Audit!)
                .ThenInclude(a => a.Editor)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Book> Items, int TotalCount)> GetFilteredAsync(
            List<int>? publisherIds, List<int>? authorIds, List<int>? genreIds,
            string? search, int pageNumber, int pageSize)
        {
            var query = _dbSet.AsQueryable();

            if (publisherIds != null && publisherIds.Any())
            {
                query = query.Where(b => publisherIds.Contains(b.PublisherId));
            }

            if (authorIds != null && authorIds.Any())
            {
                query = query.Where(b => authorIds.Contains(b.AuthorId));
            }

            if (genreIds != null && genreIds.Any())
            {
                query = query.Where(b => b.Genres.Any(item => genreIds.Contains(item.GenreId)));
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b => b.Title.ToLower().Contains(search.ToLower()));
            }

            var totalCount = await query.CountAsync();

            var books = await query
                .Include(b => b.Audit!)
                .ThenInclude(a => a.Editor)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (books, totalCount);
        }

        public async Task DeleteBook(Book book)
        {
            book.Status = BookStatus.Deleted;
            var wishlistItems = book.WishlistItems.ToList();
            foreach (var item in wishlistItems)
            {
                _context.WishlistItems.Remove(item);
            }
            await _context.SaveChangesAsync();
        }
    }
}