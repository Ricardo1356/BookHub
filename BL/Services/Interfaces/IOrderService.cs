using BL.DTOs.Order;
using BL.DTOs.OrderItem;
using DAL.Models;

namespace BL.Services.Interfaces
{
    public interface IOrderService : IPaginatedService<Order, OrderDTO, OrderCreateDTO, OrderUpdateDTO, OrderFilterDTO>
    {
        public Task<OrderItemDTO> GetItemByIdAsync(int orderId, int itemId);
        public Task<OrderItemDTO> CreateItemAsync(int orderId, OrderItemCreateDTO itemCreateDto);
        public Task<OrderItemDTO> UpdateItemAsync(int orderId, int itemId, OrderItemUpdateDTO model);
        public Task<bool> DeleteItemAsync(int orderId, int itemId);
        public Task<OrderDTO> ApplyGiftCardAsync(int orderId, string couponCode);
    }
}
