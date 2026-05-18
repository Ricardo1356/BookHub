using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Wishlist : BaseEntity
    {
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
        public required string Name { get; set; } = string.Empty;
        public virtual ICollection<WishlistItem> Items { get; set; } = new List<WishlistItem>();
    }
}