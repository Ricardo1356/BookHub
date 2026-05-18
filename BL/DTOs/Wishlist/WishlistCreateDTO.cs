using BL.DTOs.WishlistItem;

namespace BL.DTOs.Wishlist
{
    public class WishlistCreateDTO
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public List<WishlistItemCreateDTO> Items { get; set; } = new List<WishlistItemCreateDTO>();
    }
}
