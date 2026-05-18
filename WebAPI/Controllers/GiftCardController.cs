using BL.DTOs.GiftCard;
using BL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GiftCardController : ControllerBase
    {
        private readonly IGiftCardService _giftCardService;

        public GiftCardController(IGiftCardService giftCardService)
        {
            _giftCardService = giftCardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetGiftCardsFiltered([FromQuery] GiftCardFilterDTO filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _giftCardService.GetFilteredAsync(filter, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGiftCardById(int id)
        {
            var giftCard = await _giftCardService.GetGiftCardByIdWithCouponsAsync(id);
            if (giftCard == null)
            {
                return NotFound();
            }
            return Ok(giftCard);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGiftCard(GiftCardCreateDTO giftCardDto)
        {
            try
            {
                var giftCardId = await _giftCardService.CreateAsync(giftCardDto);
                return Ok(giftCardId);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGiftCard(int id, GiftCardUpdateDTO giftCardDto)
        {
            try
            {
                var giftCard = await _giftCardService.UpdateAsync(id, giftCardDto);
                if (giftCard == null)
                {
                    return NotFound();
                }
                return Ok(giftCard);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGiftCard(int id)
        {
            var success = await _giftCardService.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
