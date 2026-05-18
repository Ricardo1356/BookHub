using BL.DTOs.Wishlist;
using BL.DTOs.WishlistItem;
using DAL.Models;

namespace BL.Services.Interfaces
{
    public interface IWishlistService : IBaseService<Wishlist, WishlistDTO, WishlistCreateDTO, WishlistUpdateDTO>
    {
        public Task<WishlistDTO?> GetByUserIdAsync(int userId);
        public Task<List<WishlistDTO>> GetAllByUserIdAsync(int userId);
        public Task<WishlistItemDTO> GetItemByIdAsync(int wishlistId, int itemId);
        public Task<WishlistItemDTO> CreateItemAsync(int wishlistId, WishlistItemCreateDTO itemCreateDto);
        public Task<WishlistItemDTO> UpdateItemAsync(int wishlistId, int itemId, WishlistItemUpdateDTO itemUpdateDto);
        public Task<bool> DeleteItemAsync(int wishlistId, int itemId);
    }
}
