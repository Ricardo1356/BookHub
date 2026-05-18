using BL.DTOs.Wishlist;
using BL.DTOs.WishlistItem;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;

namespace BL.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepository;
        private readonly IWishlistItemRepository _wishlistItemRepository;

        public WishlistService(IWishlistRepository wishlistRepository, IWishlistItemRepository wishlistItemRepository)
        {
            _wishlistRepository = wishlistRepository;
            _wishlistItemRepository = wishlistItemRepository;
        }

        public async Task<List<WishlistDTO>> GetAllAsync()
        {
            var wishlists = await _wishlistRepository.GetAllAsync();
            return wishlists.Adapt<List<WishlistDTO>>();
        }

        public async Task<WishlistDTO?> GetByIdAsync(int id)
        {
            var wishlist = await _wishlistRepository.GetByIdAsync(id);
            return wishlist?.Adapt<WishlistDTO>();
        }

        public async Task<WishlistDTO?> GetByUserIdAsync(int userId)
        {
            var wishlist = await _wishlistRepository.GetByUserIdAsync(userId);
            return wishlist?.Adapt<WishlistDTO>();
        }

        public async Task<List<WishlistDTO>> GetAllByUserIdAsync(int userId)
        {
            var wishlists = await _wishlistRepository.GetAllByUserIdAsync(userId);
            return wishlists.Adapt<List<WishlistDTO>>();
        }

        public async Task<int> CreateAsync(WishlistCreateDTO createDto)
        {
            var wishlist = createDto.Adapt<Wishlist>();
            var createdWishlist = await _wishlistRepository.AddAsync(wishlist);
            return createdWishlist.Id;
        }

        public async Task<WishlistDTO?> UpdateAsync(int id, WishlistUpdateDTO updateDto)
        {
            var wishlist = await _wishlistRepository.GetByIdAsync(id);
            if (wishlist == null)
            {
                return null;
            }

            if (updateDto.Name != null)
            {
                wishlist.Name = updateDto.Name;
            }

            var updatedWishlist = await _wishlistRepository.UpdateAsync(wishlist);
            return updatedWishlist.Adapt<WishlistDTO>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _wishlistRepository.ExistsAsync(id))
            {
                return false;
            }

            await _wishlistRepository.DeleteAsync(id);
            return true;
        }

        public async Task<WishlistItemDTO> GetItemByIdAsync(int wishlistId, int itemId)
        {
            var item = await _wishlistItemRepository.GetByIdAsync(itemId);
            if (item == null || item.WishlistId != wishlistId)
            {
                throw new ArgumentException("Wishlist item not found.");
            }
            return item.Adapt<WishlistItemDTO>();
        }

        public async Task<WishlistItemDTO> CreateItemAsync(int wishlistId, WishlistItemCreateDTO itemCreateDto)
        {
            if (!await _wishlistRepository.ExistsAsync(wishlistId))
            {
                throw new ArgumentException("Wishlist not found.");
            }

            var item = itemCreateDto.Adapt<WishlistItem>();
            item.WishlistId = wishlistId;

            var createdItem = await _wishlistItemRepository.AddAsync(item);
            return createdItem.Adapt<WishlistItemDTO>();
        }

        public async Task<WishlistItemDTO> UpdateItemAsync(int wishlistId, int itemId, WishlistItemUpdateDTO itemUpdateDto)
        {
            var item = await _wishlistItemRepository.GetByIdAsync(itemId);
            if (item == null || item.WishlistId != wishlistId)
            {
                throw new ArgumentException("Wishlist item not found.");
            }

            if (itemUpdateDto.BookId.HasValue)
            {
                item.BookId = itemUpdateDto.BookId.Value;
            }
            var updatedItem = await _wishlistItemRepository.UpdateAsync(item);
            return updatedItem.Adapt<WishlistItemDTO>();
        }

        public async Task<bool> DeleteItemAsync(int wishlistId, int itemId)
        {
            var item = await _wishlistItemRepository.GetByIdAsync(itemId);
            if (item == null || item.WishlistId != wishlistId)
            {
                return false;
            }

            await _wishlistItemRepository.DeleteAsync(itemId);
            return true;
        }
    }
}