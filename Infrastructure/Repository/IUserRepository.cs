using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IUserRepository : IRepository<User>
    {
        Task<bool> ExistsAsync(string email);
        Task<User?> GetByEmailAsync(string email);
    }
}