using BL.Common;
using BL.DTOs.GiftCard;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;

namespace BL.Services
{
    public class GiftCardService : IGiftCardService
    {
        private readonly IGiftCardRepository _giftCardRepository;
        private readonly IGiftCardCouponRepository _giftCardCouponRepository;

        public GiftCardService(IGiftCardRepository giftCardRepository, IGiftCardCouponRepository giftCardCouponRepository)
        {
            _giftCardRepository = giftCardRepository;
            _giftCardCouponRepository = giftCardCouponRepository;
        }

        public async Task<int> CreateAsync(GiftCardCreateDTO createDto)
        {
            if (await _giftCardRepository.ExistsAsync(createDto.Name))
            {
                throw new ArgumentException("A gift card with this name already exists.");
            }

            var giftCard = new GiftCard
            {
                Name = createDto.Name,
                Amount = createDto.Amount,
                ValidFrom = createDto.ValidFrom,
                ValidTo = createDto.ValidTo
            };

            var createdGiftCard = await _giftCardRepository.AddAsync(giftCard);

            foreach (var couponDto in createDto.Coupons)
            {
                var coupon = new GiftCardCoupon
                {
                    GiftCardId = createdGiftCard.Id,
                    Code = couponDto.Code,
                };
                await _giftCardCouponRepository.AddAsync(coupon);
            }

            return createdGiftCard.Id;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _giftCardRepository.ExistsAsync(id))
            {
                return false;
            }
            await _giftCardRepository.DeleteAsync(id);
            return true;
        }

        public async Task<PagedResult<GiftCardDTO>> GetFilteredAsync(GiftCardFilterDTO? filter = null, int pageNumber = 1, int pageSize = 20)
        {
            var (items, totalCount) = await _giftCardRepository.GetFilteredAsync(
                filter?.Name,
                filter?.ValidFrom,
                filter?.ValidTo,
                pageNumber,
                pageSize);

            return new PagedResult<GiftCardDTO>
            {
                Items = items.Adapt<List<GiftCardDTO>>(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<GiftCardDTO>> GetAllAsync()
        {
            var items = await _giftCardRepository.GetAllAsync();
            return items.Adapt<List<GiftCardDTO>>();
        }

        public async Task<GiftCardDTO?> GetByIdAsync(int id)
        {
            var giftCard = await _giftCardRepository.GetByIdAsync(id);
            return giftCard?.Adapt<GiftCardDTO>();
        }

        public async Task<GiftCardDTO?> GetGiftCardByIdWithCouponsAsync(int id)
        {
            var giftCard = await _giftCardRepository.GetByIdWithCouponsAsync(id);
            return giftCard?.Adapt<GiftCardDTO>();
        }

        public async Task<GiftCardDTO?> UpdateAsync(int id, GiftCardUpdateDTO updateDto)
        {
            if (await _giftCardRepository.ExistsAsync(id, updateDto.Name))
            {
                throw new ArgumentException("Another gift card with this name already exists.");
            }

            var giftCard = await _giftCardRepository.GetByIdAsync(id);
            if (giftCard == null)
            {
                return null;
            }

            updateDto.Adapt(giftCard);
            var updatedGiftCard = await _giftCardRepository.UpdateAsync(giftCard);
            return updatedGiftCard.Adapt<GiftCardDTO>();
        }
    }
}
