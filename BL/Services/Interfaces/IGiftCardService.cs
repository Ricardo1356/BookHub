using BL.Common;
using BL.DTOs.GiftCard;
using DAL.Models;

namespace BL.Services.Interfaces
{
    public interface IGiftCardService : IPaginatedService<GiftCard, GiftCardDTO, GiftCardCreateDTO, GiftCardUpdateDTO, GiftCardFilterDTO>
    {
        Task<GiftCardDTO?> GetGiftCardByIdWithCouponsAsync(int id);
    }
}
