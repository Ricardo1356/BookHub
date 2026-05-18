namespace BL.DTOs.Rating
{
    public class RatingCreateDTO
    {
        public int UserId { get; set; }
        public int BookId { get; set; }
        public int Score { get; set; }
        public string? Comment { get; set; }
    }
}
