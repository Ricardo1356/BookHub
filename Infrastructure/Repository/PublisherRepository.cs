using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Infrastructure.Repository
{
    public class PublisherRepository : BaseRepository<Publisher>, IPublisherRepository
    {
        public PublisherRepository(DBContext context) : base(context) { }

        public async Task<bool> ExistsAsync(string name)
        {
            return await _context.Publishers.AnyAsync(p => p.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> ExistsAsync(int id, string name)
        {
            return await _context.Publishers.AnyAsync(p => p.Id != id && p.Name.ToLower() == name.ToLower());
        }
    }
}