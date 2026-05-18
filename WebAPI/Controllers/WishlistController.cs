using BL.DTOs.Wishlist;
using BL.DTOs.WishlistItem;
using BL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWishlists()
        {
            var wishlists = await _wishlistService.GetAllAsync();
            return Ok(wishlists);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetWishlistById(int id)
        {
            var wishlist = await _wishlistService.GetByIdAsync(id);
            if (wishlist == null)
            {
                return NotFound();
            }
            return Ok(wishlist);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWishlist(WishlistCreateDTO model)
        {
            try
            {
                var createdWishlist = await _wishlistService.CreateAsync(model);
                return Ok(createdWishlist);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateWishlist(int id, WishlistUpdateDTO model)
        {
            var updatedWishlist = await _wishlistService.UpdateAsync(id, model);
            if (updatedWishlist == null)
            {
                return NotFound();
            }
            return Ok(updatedWishlist);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteWishlist(int id)
        {
            var deleted = await _wishlistService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpGet]
        [Route("{wishlistId}/items/{itemId}")]
        public async Task<IActionResult> GetWishlistItemById(int wishlistId, int itemId)
        {
            try
            {
                var item = await _wishlistService.GetItemByIdAsync(wishlistId, itemId);
                return Ok(item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("{wishlistId}/items")]
        public async Task<IActionResult> CreateWishlistItem(int wishlistId, WishlistItemCreateDTO model)
        {
            try
            {
                var createdItem = await _wishlistService.CreateItemAsync(wishlistId, model);
                return Ok(createdItem);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("{wishlistId}/items/{itemId}")]
        public async Task<IActionResult> UpdateWishlistItem(int wishlistId, int itemId, WishlistItemUpdateDTO model)
        {
            try
            {
                var updatedItem = await _wishlistService.UpdateItemAsync(wishlistId, itemId, model);
                return Ok(updatedItem);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("{wishlistId}/items/{itemId}")]
        public async Task<IActionResult> RemoveWishlistItem(int wishlistId, int itemId)
        {
            var removed = await _wishlistService.DeleteItemAsync(wishlistId, itemId);
            if (!removed)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
