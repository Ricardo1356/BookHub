using BL.DTOs.Genre;

namespace BL.DTOs.BookGenre
{
    public class BookGenreDTO
    {
        public int Id { get; set; }
        public GenreDTO Genre { get; set; }
        public bool IsPrimary { get; set; }
    }
}
