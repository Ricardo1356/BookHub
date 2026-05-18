using BL.DTOs.Author;
using BL.DTOs.BookGenre;
using BL.DTOs.Publisher;
using BL.DTOs.User;
using DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace BL.DTOs.Book
{
    public class BookDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<BookGenreDTO> Genres { get; set; }
        [EnumDataType(typeof(BookStatus))]
        public BookStatus Status { get; set; }
        public AuthorDTO Author { get; set; }
        public PublisherDTO Publisher { get; set; }
        [Range(0, 2026, ErrorMessage = "Published year must be between 0 and 2026.")]
        public int PublishedYear { get; set; }
        public string? ISBN { get; set; }
        public decimal Price { get; set; }
        public string CoverImageUrl { get; set; }
        public int EditCount { get; set; }
        public UserDTO Editor { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
