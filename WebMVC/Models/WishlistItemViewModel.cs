using BL.DTOs.Book;
using BL.DTOs.WishlistItem;

namespace WebMVC.Models
{
    public class WishlistItemViewModel
    {
        public WishlistItemDTO Item { get; set; } = null!;
        public BookDTO Book { get; set; } = null!;
    }
}
