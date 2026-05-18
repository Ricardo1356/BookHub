using DAL.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BL.DTOs.Book
{
    public class BookUpdateDTO
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        [EnumDataType(typeof(BookStatus))]
        public BookStatus? Status { get; set; }
        public int? PrimaryGenreId { get; set; }
        public List<int>? GenreIds { get; set; }
        public int? AuthorId { get; set; }
        public int? PublisherId { get; set; }
        [Range(0, 2026, ErrorMessage = "Published year must be between 0 and 2026.")]
        public int? PublishedYear { get; set; }
        public string? ISBN { get; set; }
        public decimal? Price { get; set; }
        public IFormFile? CoverImage { get; set; }
        public string? CoverImageUrl { get; set; }
        // EditorId is set by the service from the current authenticated user
        public int? EditorId { get; set; }
    }
}
