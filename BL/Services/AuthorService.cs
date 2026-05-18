using BL.DTOs.Author;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;
using Microsoft.Extensions.Caching.Memory;

namespace BL.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        private readonly IMemoryCache _memoryCache;

        private const string AuthorsAllCacheKey = "authors_all";
        private static string AuthorByIdCacheKey(int id) => $"author_{id}";

        public AuthorService(
            IAuthorRepository authorRepository,
            IMemoryCache memoryCache)
        {
            _authorRepository = authorRepository;
            _memoryCache = memoryCache;
        }

        public async Task<List<AuthorDTO>> GetAllAsync()
        {
            if (!_memoryCache.TryGetValue(AuthorsAllCacheKey, out List<AuthorDTO> cachedAuthors))
            {
                var authors = await _authorRepository.GetAllAsync();
                cachedAuthors = authors.Adapt<List<AuthorDTO>>();

                _memoryCache.Set(
                    AuthorsAllCacheKey,
                    cachedAuthors,
                    TimeSpan.FromMinutes(30));
            }

            return cachedAuthors;
        }

        public async Task<AuthorDTO?> GetByIdAsync(int id)
        {
            var cacheKey = AuthorByIdCacheKey(id);

            if (!_memoryCache.TryGetValue(cacheKey, out AuthorDTO? cachedAuthor))
            {
                var author = await _authorRepository.GetByIdAsync(id);
                if (author == null)
                {
                    return null;
                }

                cachedAuthor = author.Adapt<AuthorDTO>();

                _memoryCache.Set(
                    cacheKey,
                    cachedAuthor,
                    TimeSpan.FromMinutes(30));
            }

            return cachedAuthor;
        }

        public async Task<int> CreateAsync(AuthorCreateDTO createDto)
        {
            if (string.IsNullOrWhiteSpace(createDto.FirstName) ||
                string.IsNullOrWhiteSpace(createDto.LastName))
            {
                throw new ArgumentException(
                    "Author first and last names must not be empty.");
            }

            var firstName = createDto.FirstName.Trim();
            var lastName = createDto.LastName.Trim();

            if (await _authorRepository.ExistsAsync(firstName, lastName))
            {
                throw new InvalidOperationException(
                    $"Author '{firstName} {lastName}' already exists.");
            }

            var author = createDto.Adapt<Author>();
            var createdAuthor = await _authorRepository.AddAsync(author);

            _memoryCache.Remove(AuthorsAllCacheKey);

            return createdAuthor.Id;
        }

        public async Task<AuthorDTO?> UpdateAsync(int id, AuthorUpdateDTO updateDto)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null)
            {
                return null;
            }

            var newFirstName = updateDto.FirstName?.Trim() ?? author.FirstName;
            var newLastName = updateDto.LastName?.Trim() ?? author.LastName;

            if (await _authorRepository.ExistsAsync(id, newFirstName, newLastName))
            {
                throw new InvalidOperationException(
                    $"Author '{newFirstName} {newLastName}' already exists.");
            }

            updateDto.Adapt(author);

            var updatedAuthor = await _authorRepository.UpdateAsync(author);

            _memoryCache.Remove(AuthorsAllCacheKey);
            _memoryCache.Remove(AuthorByIdCacheKey(id));

            return updatedAuthor.Adapt<AuthorDTO>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _authorRepository.ExistsAsync(id))
            {
                return false;
            }

            await _authorRepository.DeleteAsync(id);

            _memoryCache.Remove(AuthorsAllCacheKey);
            _memoryCache.Remove(AuthorByIdCacheKey(id));

            return true;
        }
    }
}
