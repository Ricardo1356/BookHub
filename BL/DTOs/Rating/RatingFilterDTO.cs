namespace BL.DTOs.Rating
{
    public class RatingFilterDto
    {
        public List<int>? UserIds { get; set; }
        public List<int>? BookIds { get; set; }
        public int? MinScore { get; set; }
        public int? MaxScore { get; set; }
    }
}
