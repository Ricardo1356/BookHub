using BL.DTOs.Suggestion;
using BL.Services.Interfaces;
using DAL.Data;
using DAL.Models;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace BL.Services
{
    public class SearchService : ISearchService
    {
        private readonly IDbContextFactory<DBContext> _dbContextFactory;

        public SearchService(IDbContextFactory<DBContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<SearchSuggestionDTO> GetSuggestionsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new SearchSuggestionDTO();
            }
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            query = query.ToLower();

            var books = await dbContext.Set<Book>()
                .Where(b => b.Title.ToLower().Contains(query))
                .OrderBy(b => b.Title)
                .Take(5)
                .Select(b => new SuggestionItemDTO(b.Id, b.Title, "Book"))
                .ToListAsync();

            var categories = await dbContext.Set<Genre>()
                .Where(g => g.Name.ToLower().Contains(query))
                .OrderBy(g => g.Name)
                .Take(5)
                .Select(g => new SuggestionItemDTO(g.Id, g.Name, "Category"))
                .ToListAsync();

            var manufacturers = await dbContext.Set<Publisher>()
                .Where(p => p.Name.ToLower().Contains(query))
                .OrderBy(p => p.Name)
                .Take(5)
                .Select(p => new SuggestionItemDTO(p.Id, p.Name, "Manufacturer"))
                .ToListAsync();

            return new SearchSuggestionDTO
            {
                Books = books,
                Categories = categories,
                Manufacturers = manufacturers
            };
        }
    }
}
