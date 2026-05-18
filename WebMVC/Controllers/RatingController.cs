using BL.DTOs.Rating;
using BL.Services.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    [Authorize]
    public class RatingController : Controller
    {
        private readonly IRatingService _ratingService;
        private readonly UserManager<LocalIdentityUser> _userManager;

        public RatingController(
            IRatingService ratingService,
            UserManager<LocalIdentityUser> userManager)
        {
            _ratingService = ratingService;
            _userManager = userManager;
        }

        private async Task<int> GetCurrentUserIdAsync()
        {
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) throw new UnauthorizedAccessException("User is not authenticated.");
            return identityUser.UserId;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(int bookId, int score, string? comment)
        {
            if (score < 1 || score > 5)
            {
                TempData["ErrorMessage"] = "Rating score must be between 1 and 5.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var userId = await GetCurrentUserIdAsync();

            try
            {
                var existingRating = await _ratingService.GetByUserAndBookAsync(userId, bookId);

                if (existingRating != null)
                {
                    var updateDto = new RatingUpdateDTO
                    {
                        Score = score,
                        Comment = comment
                    };
                    await _ratingService.UpdateAsync(existingRating.Id, updateDto);
                    TempData["SuccessMessage"] = "Rating updated successfully.";
                }
                else
                {
                    var createDto = new RatingCreateDTO
                    {
                        UserId = userId,
                        BookId = bookId,
                        Score = score,
                        Comment = comment
                    };
                    await _ratingService.CreateAsync(createDto);
                    TempData["SuccessMessage"] = "Rating submitted successfully.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error saving rating: {ex.Message}";
            }

            return RedirectToAction("Details", "Books", new { id = bookId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int bookId)
        {
            var userId = await GetCurrentUserIdAsync();

            var rating = await _ratingService.GetByIdAsync(id);
            if (rating == null || rating.UserId != userId)
            {
                TempData["ErrorMessage"] = "Rating not found or access denied.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var deleted = await _ratingService.DeleteAsync(id);
            if (deleted)
            {
                TempData["SuccessMessage"] = "Rating deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete rating.";
            }

            return RedirectToAction("Details", "Books", new { id = bookId });
        }
    }
}
