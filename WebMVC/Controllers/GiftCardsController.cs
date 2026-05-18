using BL.DTOs.GiftCard;
using BL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GiftCardsController : Controller
    {
        private readonly IGiftCardService _giftCardService;

        public GiftCardsController(IGiftCardService giftCardService)
        {
            _giftCardService = giftCardService;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] GiftCardFilterDTO? filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _giftCardService.GetFilteredAsync(filter, pageNumber, pageSize);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var giftCard = await _giftCardService.GetGiftCardByIdWithCouponsAsync(id);
            if (giftCard == null)
            {
                return NotFound();
            }
            return View(giftCard);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new GiftCardCreateDTO
            {
                Name = "",
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMonths(6)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GiftCardCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                var giftCardId = await _giftCardService.CreateAsync(dto);
                TempData["SuccessMessage"] = $"Gift Card '{dto.Name}' created successfully with {dto.Coupons.Count} coupon(s).";
                return RedirectToAction(nameof(Details), new { id = giftCardId });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var giftCard = await _giftCardService.GetGiftCardByIdWithCouponsAsync(id);
            if (giftCard == null)
            {
                return NotFound();
            }

            var updateDto = new GiftCardUpdateDTO
            {
                Name = giftCard.Name,
                Amount = giftCard.Amount,
                ValidFrom = giftCard.ValidFrom,
                ValidTo = giftCard.ValidTo
            };

            ViewBag.GiftCardId = id;
            ViewBag.GiftCard = giftCard;

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, GiftCardUpdateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var giftCard = await _giftCardService.GetGiftCardByIdWithCouponsAsync(id);
                ViewBag.GiftCardId = id;
                ViewBag.GiftCard = giftCard;
                return View(dto);
            }

            try
            {
                var updated = await _giftCardService.UpdateAsync(id, dto);
                if (updated == null)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = $"Gift Card '{dto.Name}' updated successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var giftCard = await _giftCardService.GetGiftCardByIdWithCouponsAsync(id);
                ViewBag.GiftCardId = id;
                ViewBag.GiftCard = giftCard;
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var giftCard = await _giftCardService.GetGiftCardByIdWithCouponsAsync(id);
            if (giftCard == null)
            {
                return NotFound();
            }
            return View(giftCard);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _giftCardService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = $"Gift Card #{id} deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
