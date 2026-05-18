using BL.DTOs.Genre;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;
using Microsoft.Extensions.Caching.Memory;

namespace BL.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        private readonly IMemoryCache _memoryCache;
        private const string GenresAllCacheKey = "genres_all";
        private static string GenreByIdCacheKey(int id) => $"genre_{id}";

        public GenreService(IGenreRepository genreRepository, IMemoryCache memoryCache)
        {
            _genreRepository = genreRepository;
            _memoryCache = memoryCache;
        }

        public async Task<List<GenreDTO>> GetAllAsync()
        {
            if (!_memoryCache.TryGetValue(GenresAllCacheKey, out List<GenreDTO> cachedGenres))
            {
                var genres = await _genreRepository.GetAllAsync();
                cachedGenres = genres.Adapt<List<GenreDTO>>();

                var cacheOptions = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                };

                _memoryCache.Set(GenresAllCacheKey, cachedGenres, cacheOptions);
            }

            return cachedGenres;
        }
        public async Task<GenreDTO?> GetByIdAsync(int id)
        {
            var cacheKey = GenreByIdCacheKey(id);

            if (!_memoryCache.TryGetValue(cacheKey, out GenreDTO? cachedGenre))
            {
                var genre = await _genreRepository.GetByIdAsync(id);
                if (genre == null)
                {
                    return null;
                }

                cachedGenre = genre.Adapt<GenreDTO>();

                _memoryCache.Set(
                    cacheKey,
                    cachedGenre,
                    TimeSpan.FromMinutes(30));
            }

            return cachedGenre;
        }

        public async Task<int> CreateAsync(GenreCreateDTO model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                throw new System.ArgumentException("Genre name must not be empty.");
            }

            bool exists = await _genreRepository.ExistsAsync(model.Name);

            if (exists)
            {
                throw new InvalidOperationException($"A genre with the name '{model.Name}' already exists.");
            }

            var genre = model.Adapt<Genre>();
            var createdGenre = await _genreRepository.AddAsync(genre);
            _memoryCache.Remove(GenresAllCacheKey);
            return createdGenre.Id;
        }

        public async Task<GenreDTO?> UpdateAsync(int id, GenreUpdateDTO model)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            if (genre == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                if (await _genreRepository.ExistsAsync(id, model.Name))
                {
                    throw new InvalidOperationException($"A genre with the name '{model.Name}' already exists.");
                }
                genre.Name = model.Name;
            }

            var updatedGenre = await _genreRepository.UpdateAsync(genre);
            _memoryCache.Remove(GenresAllCacheKey);
            _memoryCache.Remove(GenreByIdCacheKey(id));
            return updatedGenre.Adapt<GenreDTO>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _genreRepository.ExistsAsync(id))
            {
                return false;
            }
            await _genreRepository.DeleteAsync(id);
            _memoryCache.Remove(GenresAllCacheKey);
            _memoryCache.Remove(GenreByIdCacheKey(id));
            return true;
        }
    }
}