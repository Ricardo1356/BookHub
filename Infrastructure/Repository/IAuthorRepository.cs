using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IAuthorRepository : IRepository<Author>
    {
        Task<bool> ExistsAsync(string firstName, string lastName);
        Task<bool> ExistsAsync(int id, string firstName, string lastName);
    }
}
