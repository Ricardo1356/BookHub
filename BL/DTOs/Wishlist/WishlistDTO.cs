using BL.DTOs.WishlistItem;

namespace BL.DTOs.Wishlist
{
    public class WishlistDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public List<WishlistItemDTO> Items { get; set; } = new List<WishlistItemDTO>();
    }
}
