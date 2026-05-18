namespace BL.DTOs.Rating
{
    public class RatingDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public int Score { get; set; }
        public string? Comment { get; set; }
    }
}
