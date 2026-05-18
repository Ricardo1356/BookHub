using BL.DTOs.Order;
using BL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DAL.Models;

namespace WebMVC.Controllers
{
    [Authorize]
    public class MyOrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly UserManager<LocalIdentityUser> _userManager;

        public MyOrdersController(
            IOrderService orderService,
            UserManager<LocalIdentityUser> userManager)
        {
            _orderService = orderService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null)
            {
                return Unauthorized();
            }

            var filter = new OrderFilterDTO
            {
                UserIds = new List<int> { identityUser.UserId }
            };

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

            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null || order.UserId != identityUser.UserId)
            {
                return Forbid();
            }

            return View(order);
        }
    }
}
