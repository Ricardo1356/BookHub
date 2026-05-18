using BL.DTOs.Suggestion;
using BL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;
        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }
        [HttpGet("suggestions")]
        public async Task<ActionResult<SearchSuggestionDTO>> GetSuggestions([FromQuery] string query)
        {
            var result = await _searchService.GetSuggestionsAsync(query);
            return Ok(result);
        }
    }
}
