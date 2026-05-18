using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class GenreRepository : BaseRepository<Genre>, IGenreRepository
    {
        public GenreRepository(DBContext context) : base(context) { }

        public async Task<bool> ExistsAsync(string name)
        {
            return await _context.Genres.AnyAsync(g => g.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> ExistsAsync(int id, string name)
        {
            return await _context.Genres.AnyAsync(g => g.Id != id && g.Name.ToLower() == name.ToLower());
        }
    }
}