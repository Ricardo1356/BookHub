using BL.DTOs.Order;
using BL.DTOs.OrderItem;
using BL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrdersFiltered([FromQuery] OrderFilterDTO filter)
        {
            var result = await _orderService.GetFilteredAsync(filter);
            return Ok(result);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderCreateDTO orderDto)
        {
            try
            {
                var createdOrder = await _orderService.CreateAsync(orderDto);
                return Ok(createdOrder);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, OrderUpdateDTO updateDto)
        {
            try
            {
                var updatedOrder = await _orderService.UpdateAsync(id, updateDto);
                return Ok(updatedOrder);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var deleted = await _orderService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpGet]
        [Route("{orderId}/items/{itemId}")]
        public async Task<IActionResult> GetOrderItem(int orderId, int itemId)
        {
            try
            {
                var item = await _orderService.GetItemByIdAsync(orderId, itemId);
                return Ok(item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut]
        [Route("{orderId}/items/{itemId}")]
        public async Task<IActionResult> UpdateOrderItem(int orderId, int itemId, OrderItemUpdateDTO updateItemDto)
        {
            try
            {
                var updatedItem = await _orderService.UpdateItemAsync(orderId, itemId, updateItemDto);
                return Ok(updatedItem);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Route("{orderId}/items")]
        public async Task<IActionResult> CreateOrderItem(int orderId, OrderItemCreateDTO createItemDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdItem = await _orderService.CreateItemAsync(orderId, createItemDto);
                return CreatedAtAction(
                    nameof(GetOrderItem),
                    new { orderId = orderId, itemId = createdItem.Id },
                    createdItem);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete]
        [Route("{orderId}/items/{itemId}")]
        public async Task<IActionResult> RemoveOrderItem(int orderId, int itemId)
        {
            var removed = await _orderService.DeleteItemAsync(orderId, itemId);
            if (!removed)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPost]
        [Route("{orderId}/apply-gift-card")]
        public async Task<IActionResult> ApplyGiftCard(int orderId, [FromBody] ApplyGiftCardRequest request)
        {
            try
            {
                var updatedOrder = await _orderService.ApplyGiftCardAsync(orderId, request.CouponCode);
                return Ok(updatedOrder);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class ApplyGiftCardRequest
    {
        public required string CouponCode { get; set; }
    }
}
