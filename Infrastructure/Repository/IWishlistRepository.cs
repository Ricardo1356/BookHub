using DAL.Models;

namespace Infrastructure.Repository
{
    public interface IWishlistRepository : IRepository<Wishlist>
    {
        Task<Wishlist?> GetByUserIdAsync(int userId);
        Task<List<Wishlist>> GetAllByUserIdAsync(int userId);
        Task<Wishlist?> GetByIdWithItemsAsync(int id);
    }
}