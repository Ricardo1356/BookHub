namespace BL.DTOs.Suggestion
{
    public class SearchSuggestionDTO
    {
        public IEnumerable<SuggestionItemDTO> Books { get; set; } = new List<SuggestionItemDTO>();
        public IEnumerable<SuggestionItemDTO> Categories { get; set; } = new List<SuggestionItemDTO>();
        public IEnumerable<SuggestionItemDTO> Manufacturers { get; set; } = new List<SuggestionItemDTO>();
    }
}
