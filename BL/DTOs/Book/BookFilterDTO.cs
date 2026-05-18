namespace BL.DTOs.Book
{
    public class BookFilterDto
    {
        public string? Search { get; set; }
        public List<int>? PublisherIds { get; set; }
        public List<int>? AuthorIds { get; set; }
        public List<int>? GenreIds { get; set; }
    }
}
