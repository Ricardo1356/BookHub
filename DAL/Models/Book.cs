using DAL.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class Book : BaseEntity
    {
        public required string Title { get; set; }
        [ForeignKey("Author")]
        public int AuthorId { get; set; }
        public virtual Author Author { get; set; } = null!;
        public int PublishedYear { get; set; }
        public BookStatus Status { get; set; }
        public required string Description { get; set; }
        public string? ISBN { get; set; }
        [ForeignKey("Publisher")]
        public int PublisherId { get; set; }
        public virtual Publisher Publisher { get; set; } = null!;
        public string? CoverImageUrl { get; set; }
        public decimal Price { get; set; }
        public virtual ICollection<BookGenre> Genres { get; set; } = new List<BookGenre>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public virtual ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
        public virtual AuditBook? Audit { get; set; }
    }
}
