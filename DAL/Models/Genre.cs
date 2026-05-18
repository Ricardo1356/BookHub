using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Genre : BaseEntity
    {
        [Required]
        public required string Name { get; set; }
        public virtual ICollection<BookGenre> Books { get; set; } = new List<BookGenre>();
    }
}