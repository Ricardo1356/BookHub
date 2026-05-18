using BL.DTOs.Rating;
using BL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetRatingsFiltered([FromQuery] RatingFilterDto? filter)
        {
            var result = await _ratingService.GetFilteredAsync(filter);
            return Ok(result);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetRatingById(int id)
        {
            var rating = await _ratingService.GetByIdAsync(id);
            if (rating == null)
            {
                return NotFound();
            }
            return Ok(rating);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRating(RatingCreateDTO createDto)
        {
            try
            {
                var createdRating = await _ratingService.CreateAsync(createDto);
                return Ok(createdRating);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateRating(int id, RatingUpdateDTO updateDto)
        {
            var updatedRating = await _ratingService.UpdateAsync(id, updateDto);
            if (updatedRating == null)
            {
                return NotFound();
            }
            return Ok(updatedRating);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRating(int id)
        {
            var deleted = await _ratingService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
