using DAL.Data;
using DAL.Models;

namespace Infrastructure.Repository
{
    public class WishlistItemRepository : BaseRepository<WishlistItem>, IWishlistItemRepository
    {
        public WishlistItemRepository(DBContext context) : base(context) { }
    }
}