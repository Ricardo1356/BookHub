using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IGenreRepository : IRepository<Genre>
    {
        Task<bool> ExistsAsync(string name);
        Task<bool> ExistsAsync(int id, string name);
    }
}
