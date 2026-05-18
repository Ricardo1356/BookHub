using BL.Common;
using BL.DTOs.Order;
using BL.DTOs.OrderItem;
using BL.Helpers;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;

namespace BL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IGiftCardCouponRepository _giftCardCouponRepository;

        public OrderService(IOrderRepository orderRepository, IOrderItemRepository orderItemRepository, IGiftCardCouponRepository giftCardCouponRepository)
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _giftCardCouponRepository = giftCardCouponRepository;
        }

        public async Task<List<OrderDTO>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            return orders.Adapt<List<OrderDTO>>();
        }

        public async Task<PagedResult<OrderDTO>> GetFilteredAsync(OrderFilterDTO? filter, int pageNumber = 1, int pageSize = 20)
        {
            var (items, totalCount) = await _orderRepository.GetFilteredAsync(
                filter?.UserIds, filter?.Statuses, filter?.PaymentStatuses, filter?.FromDate, filter?.ToDate, pageNumber, pageSize);

            return new PagedResult<OrderDTO>
            {
                Items = items.Adapt<List<OrderDTO>>(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            return order?.Adapt<OrderDTO>();
        }

        public async Task<int> CreateAsync(OrderCreateDTO model)
        {
            var order = model.Adapt<Order>();

            if (!string.IsNullOrWhiteSpace(model.GiftCardCouponCode))
            {
                await ApplyGiftCardCouponAsync(order, model.GiftCardCouponCode);
            }

            order.RecalculateTotal();
            var createdOrder = await _orderRepository.AddAsync(order);
            return createdOrder.Id;
        }

        public async Task<OrderDTO?> UpdateAsync(int id, OrderUpdateDTO model)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                return null;
            }

            if (model.Status != null)
            {
                order.Status = model.Status.Value;
            }

            if (model.PaymentStatus != null)
            {
                order.PaymentStatus = model.PaymentStatus.Value;
            }

            var updatedOrder = await _orderRepository.UpdateAsync(order);
            return updatedOrder.Adapt<OrderDTO>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _orderRepository.ExistsAsync(id))
            {
                return false;
            }

            await _orderRepository.DeleteAsync(id);
            return true;
        }

        public async Task<OrderItemDTO> GetItemByIdAsync(int orderId, int itemId)
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
            var item = order?.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
            {
                throw new ArgumentException("Order item not found");
            }

            return item.Adapt<OrderItemDTO>();
        }

        public async Task<OrderItemDTO> CreateItemAsync(int orderId, OrderItemCreateDTO model)
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
            if (order == null)
            {
                throw new ArgumentException("Order not found");
            }

            var item = model.Adapt<OrderItem>();
            order.Items.Add(item);
            order.RecalculateTotal();

            await _orderRepository.UpdateAsync(order);
            return item.Adapt<OrderItemDTO>();
        }

        public async Task<OrderItemDTO> UpdateItemAsync(int orderId, int itemId, OrderItemUpdateDTO model)
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
            if (order == null)
            {
                throw new ArgumentException("Order not found");
            }

            var item = order.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
            {
                throw new ArgumentException("Order item not found");
            }

            if (model.Quantity.HasValue)
            {
                item.Quantity = model.Quantity.Value;
            }

            if (model.UnitPrice.HasValue)
            {
                item.UnitPrice = model.UnitPrice.Value;
            }

            order.RecalculateTotal();
            await _orderRepository.UpdateAsync(order);
            return item.Adapt<OrderItemDTO>();
        }

        public async Task<bool> DeleteItemAsync(int orderId, int itemId)
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
            if (order == null)
            {
                return false;
            }

            var item = order.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
            {
                return false;
            }

            order.Items.Remove(item);
            order.RecalculateTotal();
            await _orderRepository.UpdateAsync(order);
            return true;
        }

        public async Task<OrderDTO> ApplyGiftCardAsync(int orderId, string couponCode)
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
            if (order == null)
            {
                throw new ArgumentException("Order not found");
            }

            if (order.GiftCardCouponId.HasValue)
            {
                throw new ArgumentException("A gift card has already been applied to this order.");
            }

            await ApplyGiftCardCouponAsync(order, couponCode);
            order.RecalculateTotal();
            var updatedOrder = await _orderRepository.UpdateAsync(order);
            return updatedOrder.Adapt<OrderDTO>();
        }

        private async Task ApplyGiftCardCouponAsync(Order order, string couponCode)
        {
            var coupon = await _giftCardCouponRepository.GetByCodeAsync(couponCode);

            if (coupon == null)
            {
                throw new ArgumentException($"Gift card coupon '{couponCode}' not found.");
            }

            if (coupon.IsUsed)
            {
                throw new ArgumentException($"Gift card coupon '{couponCode}' has already been used.");
            }

            if (coupon.GiftCard == null)
            {
                throw new ArgumentException($"Gift card for coupon '{couponCode}' not found.");
            }

            var now = DateTime.UtcNow;
            if (now < coupon.GiftCard.ValidFrom || now > coupon.GiftCard.ValidTo)
            {
                throw new ArgumentException($"Gift card coupon '{couponCode}' is not valid at this time.");
            }

            coupon.IsUsed = true;
            order.GiftCardCouponId = coupon.Id;
            order.GiftCardCoupon = coupon;

            await _giftCardCouponRepository.UpdateAsync(coupon);
        }
    }
}