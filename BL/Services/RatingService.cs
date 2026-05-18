using BL.Common;
using BL.DTOs.Rating;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;

namespace BL.Services
{
    public class RatingService : IRatingService
    {
        private readonly IRatingRepository _ratingRepository;

        public RatingService(IRatingRepository ratingRepository)
        {
            _ratingRepository = ratingRepository;
        }

        public async Task<List<RatingDTO>> GetAllAsync()
        {
            var ratings = await _ratingRepository.GetAllAsync();
            return ratings.Adapt<List<RatingDTO>>();
        }

        public async Task<PagedResult<RatingDTO>> GetFilteredAsync(RatingFilterDto? filter = null, int pageNumber = 1, int pageSize = 20)
        {
            var (items, totalCount) = await _ratingRepository.GetFilteredAsync(
                filter?.UserIds,
                filter?.BookIds,
                filter?.MinScore,
                filter?.MaxScore,
                pageNumber,
                pageSize);

            return new PagedResult<RatingDTO>
            {
                Items = items.Adapt<List<RatingDTO>>(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<RatingDTO?> GetByIdAsync(int id)
        {
            var rating = await _ratingRepository.GetByIdAsync(id);
            return rating?.Adapt<RatingDTO>();
        }

        public async Task<int> CreateAsync(RatingCreateDTO createDto)
        {
            var rating = createDto.Adapt<Rating>();
            var createdRating = await _ratingRepository.AddAsync(rating);
            return createdRating.Id;
        }

        public async Task<RatingDTO?> UpdateAsync(int id, RatingUpdateDTO updateDto)
        {
            var rating = await _ratingRepository.GetByIdAsync(id);
            if (rating == null)
            {
                return null;
            }

            if (updateDto.Score.HasValue)
            {
                rating.Score = updateDto.Score.Value;
            }
            if (updateDto.Comment != null)
            {
                rating.Comment = updateDto.Comment;
            }

            var updatedRating = await _ratingRepository.UpdateAsync(rating);
            return updatedRating.Adapt<RatingDTO>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _ratingRepository.ExistsAsync(id))
            {
                return false;
            }
            await _ratingRepository.DeleteAsync(id);
            return true;
        }

        public async Task<List<RatingDTO>> GetByBookIdAsync(int bookId)
        {
            var ratings = await _ratingRepository.GetByBookIdAsync(bookId);
            return ratings.Adapt<List<RatingDTO>>();
        }

        public async Task<RatingDTO?> GetByUserAndBookAsync(int userId, int bookId)
        {
            var rating = await _ratingRepository.GetByUserAndBookAsync(userId, bookId);
            return rating?.Adapt<RatingDTO>();
        }
    }
}