using BL.DTOs.Publisher;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;
using Microsoft.Extensions.Caching.Memory;

namespace BL.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly IPublisherRepository _publisherRepository;
        private readonly IMemoryCache _memoryCache;

        private const string PublishersAllCacheKey = "publishers_all";
        private static string PublisherByIdCacheKey(int id) => $"publisher_{id}";

        public PublisherService(
            IPublisherRepository publisherRepository,
            IMemoryCache memoryCache)
        {
            _publisherRepository = publisherRepository;
            _memoryCache = memoryCache;
        }

        public async Task<List<PublisherDTO>> GetAllAsync()
        {
            if (!_memoryCache.TryGetValue(PublishersAllCacheKey, out List<PublisherDTO> cachedPublishers))
            {
                var publishers = await _publisherRepository.GetAllAsync();
                cachedPublishers = publishers.Adapt<List<PublisherDTO>>();

                _memoryCache.Set(
                    PublishersAllCacheKey,
                    cachedPublishers,
                    TimeSpan.FromMinutes(30));
            }

            return cachedPublishers;
        }

        public async Task<PublisherDTO?> GetByIdAsync(int id)
        {
            var cacheKey = PublisherByIdCacheKey(id);

            if (!_memoryCache.TryGetValue(cacheKey, out PublisherDTO? cachedPublisher))
            {
                var publisher = await _publisherRepository.GetByIdAsync(id);
                if (publisher == null)
                {
                    return null;
                }

                cachedPublisher = publisher.Adapt<PublisherDTO>();

                _memoryCache.Set(
                    cacheKey,
                    cachedPublisher,
                    TimeSpan.FromMinutes(30));
            }

            return cachedPublisher;
        }

        public async Task<int> CreateAsync(PublisherCreateDTO model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                throw new ArgumentException("Publisher name must not be empty.");
            }

            if (await _publisherRepository.ExistsAsync(model.Name))
            {
                throw new InvalidOperationException(
                    $"A publisher with the name '{model.Name}' already exists.");
            }

            var publisher = model.Adapt<Publisher>();
            var createdPublisher = await _publisherRepository.AddAsync(publisher);

            _memoryCache.Remove(PublishersAllCacheKey);

            return createdPublisher.Id;
        }

        public async Task<PublisherDTO?> UpdateAsync(int id, PublisherUpdateDTO model)
        {
            var publisher = await _publisherRepository.GetByIdAsync(id);
            if (publisher == null)
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                if (await _publisherRepository.ExistsAsync(id, model.Name))
                {
                    throw new InvalidOperationException(
                        $"A publisher with the name '{model.Name}' already exists.");
                }

                publisher.Name = model.Name;
            }

            var updatedPublisher = await _publisherRepository.UpdateAsync(publisher);
            _memoryCache.Remove(PublishersAllCacheKey);
            _memoryCache.Remove(PublisherByIdCacheKey(id));

            return updatedPublisher.Adapt<PublisherDTO>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _publisherRepository.ExistsAsync(id))
            {
                return false;
            }

            await _publisherRepository.DeleteAsync(id);

            _memoryCache.Remove(PublishersAllCacheKey);
            _memoryCache.Remove(PublisherByIdCacheKey(id));

            return true;
        }
    }
}
