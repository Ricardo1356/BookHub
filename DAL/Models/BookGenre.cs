using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    public class BookGenre : BaseEntity
    {
        [ForeignKey("Book")]
        public int BookId { get; set; }
        public virtual Book Book { get; set; } = null!;
        [ForeignKey("Genre")]
        public int GenreId { get; set; }
        public virtual Genre Genre { get; set; } = null!;
        public bool IsPrimary { get; set; } = false;
    }
}
