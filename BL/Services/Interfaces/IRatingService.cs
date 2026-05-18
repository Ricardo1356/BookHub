using BL.DTOs.Rating;
using DAL.Models;

namespace BL.Services.Interfaces
{
    public interface IRatingService : IPaginatedService<Rating, RatingDTO, RatingCreateDTO, RatingUpdateDTO, RatingFilterDto>
    {
        Task<List<RatingDTO>> GetByBookIdAsync(int bookId);
        Task<RatingDTO?> GetByUserAndBookAsync(int userId, int bookId);
    }
}
