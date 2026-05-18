using BL.DTOs.Order;
using DAL.Models;
using Mapster;

namespace BL.Mappings
{
    public static class OrderMappingConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Order, OrderDTO>
             .NewConfig()
             .Map(dest => dest.GiftCardCouponCode, src => src.GiftCardCoupon != null ? src.GiftCardCoupon.Code : null)
             .Map(dest => dest.GiftCardDiscount, src => src.GiftCardCoupon != null && src.GiftCardCoupon.GiftCard != null ? src.GiftCardCoupon.GiftCard.Amount : (decimal?)null);
        }
    }
}
