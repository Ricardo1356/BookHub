using System.ComponentModel.DataAnnotations;
using DAL.Enums;

namespace DAL.Models
{
    public class User : BaseEntity
    {
        public required string Username { get; set; }

        [EmailAddress]
        public required string Email { get; set; }
        public UserRole Role { get; set; } = UserRole.User;

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
    }
}