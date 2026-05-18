using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class WishlistItem : BaseEntity
    {
        [ForeignKey(nameof(Wishlist))]
        public int WishlistId { get; set; }
        public virtual Wishlist Wishlist { get; set; } = null!;
        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }
        public virtual Book Book { get; set; } = null!;
    }
}
