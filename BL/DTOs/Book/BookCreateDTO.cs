using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BL.DTOs.Book
{
    public class BookCreateDTO
    {
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Primary genre is required")]
        public int PrimaryGenreId { get; set; }
        [MinLength(1, ErrorMessage = "Select at least one genre.")]
        public List<int> GenreIds { get; set; } = new List<int>();
        [Required(ErrorMessage = "Author is required")]
        public int AuthorId { get; set; }
        [Required(ErrorMessage = "Publisher is required")]
        public int PublisherId { get; set; }
        [Range(0, 2026, ErrorMessage = "Published year must be between 0 and 2026")]
        public int PublishedYear { get; set; }
        public string? ISBN { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Cover Image is Required")]
        public IFormFile? CoverImage { get; set; }
    }
}
