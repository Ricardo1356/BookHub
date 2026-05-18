using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IPublisherRepository : IRepository<Publisher>
    {
        Task<bool> ExistsAsync(string name);
        Task<bool> ExistsAsync(int id, string name);
    }
}
