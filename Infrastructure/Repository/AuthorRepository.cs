using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class AuthorRepository : BaseRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(DBContext context) : base(context) { }

        public async Task<bool> ExistsAsync(string firstName, string lastName)
        {
            return await _context.Authors
                .AnyAsync(a => a.FirstName.ToLower() == firstName.ToLower() && a.LastName.ToLower() == lastName.ToLower());
        }

        public async Task<bool> ExistsAsync(int id, string firstName, string lastName)
        {
            return await _context.Authors
                .AnyAsync(a =>
                    a.Id != id &&
                    a.FirstName.ToLower() == firstName.ToLower() &&
                    a.LastName.ToLower() == lastName.ToLower());
        }
    }
}