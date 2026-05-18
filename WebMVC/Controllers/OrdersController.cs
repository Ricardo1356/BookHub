using BL.DTOs.Order;
using BL.DTOs.OrderItem;
using BL.Services.Interfaces;
using DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;
        private readonly IBookService _bookService;

        public OrdersController(IOrderService orderService, IUserService userService, IBookService bookService)
        {
            _orderService = orderService;
            _userService = userService;
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] OrderFilterDTO? filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _orderService.GetFilteredAsync(filter, pageNumber, pageSize);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var users = await _userService.GetAllAsync();
            ViewBag.Users = new SelectList(users, "Id", "Email");
            ViewBag.Statuses = new SelectList(Enum.GetValues<OrderStatus>());
            return View(new OrderCreateDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var users = await _userService.GetAllAsync();
                ViewBag.Users = new SelectList(users, "Id", "Email");
                ViewBag.Statuses = new SelectList(Enum.GetValues<OrderStatus>());
                return View(dto);
            }

            try
            {
                var orderId = await _orderService.CreateAsync(dto);
                TempData["SuccessMessage"] = $"Order #{orderId} created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var users = await _userService.GetAllAsync();
                ViewBag.Users = new SelectList(users, "Id", "Email");
                ViewBag.Statuses = new SelectList(Enum.GetValues<OrderStatus>());
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            ViewBag.OrderId = id;
            ViewBag.Order = order;
            ViewBag.Statuses = new SelectList(Enum.GetValues<OrderStatus>(), order.Status);
            
            return View(new OrderUpdateDTO { Status = order.Status });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, OrderUpdateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var order = await _orderService.GetByIdAsync(id);
                ViewBag.OrderId = id;
                ViewBag.Order = order;
                ViewBag.Statuses = new SelectList(Enum.GetValues<OrderStatus>());
                return View(dto);
            }

            var updated = await _orderService.UpdateAsync(id, dto);
            if (updated == null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = $"Order #{id} status updated to {dto.Status}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _orderService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = $"Order #{id} deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> AddItem(int orderId)
        {
            var order = await _orderService.GetByIdAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            var books = await _bookService.GetAllAsync();
            ViewBag.OrderId = orderId;
            ViewBag.Order = order;
            ViewBag.Books = new SelectList(books, "Id", "Title");
            
            return View(new OrderItemCreateDTO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(int orderId, OrderItemCreateDTO dto)
        {
            if (!ModelState.IsValid)
            {
                var order = await _orderService.GetByIdAsync(orderId);
                if (order == null)
                {
                    return NotFound();
                }

                var books = await _bookService.GetAllAsync();
                ViewBag.OrderId = orderId;
                ViewBag.Order = order;
                ViewBag.Books = new SelectList(books, "Id", "Title");
                return View(dto);
            }

            try
            {
                var createdItem = await _orderService.CreateItemAsync(orderId, dto);
                TempData["SuccessMessage"] = $"Item added to order #{orderId} successfully.";
                return RedirectToAction(nameof(Details), new { id = orderId });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var order = await _orderService.GetByIdAsync(orderId);
                if (order == null)
                {
                    return NotFound();
                }

                var books = await _bookService.GetAllAsync();
                ViewBag.OrderId = orderId;
                ViewBag.Order = order;
                ViewBag.Books = new SelectList(books, "Id", "Title");
                return View(dto);
            }
        }
    }
}

