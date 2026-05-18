using BL.DTOs.Suggestion;

namespace BL.Services.Interfaces
{
    public interface ISearchService
    {
        Task<SearchSuggestionDTO> GetSuggestionsAsync(string query);
    }
}
