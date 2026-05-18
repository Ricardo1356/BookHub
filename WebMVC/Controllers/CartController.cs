using BL.DTOs.Order;
using BL.DTOs.OrderItem;
using BL.Services.Interfaces;
using DAL.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebMVC.Models;

namespace WebMVC.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IOrderService _orderService;
        private readonly UserManager<DAL.Models.LocalIdentityUser> _userManager;
        private const string CartSessionKey = "Cart";

        public CartController(
            IBookService bookService,
            IOrderService orderService,
            UserManager<DAL.Models.LocalIdentityUser> userManager)
        {
            _bookService = bookService;
            _orderService = orderService;
            _userManager = userManager;
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int bookId, int quantity = 1)
        {
            var book = await _bookService.GetByIdAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }

            if (book.Status != BookStatus.Active)
            {
                TempData["ErrorMessage"] = "This book is not available for purchase.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(x => x.BookId == bookId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    BookId = bookId,
                    BookTitle = book.Title,
                    UnitPrice = book.Price,
                    Quantity = quantity,
                    CoverImageUrl = book.CoverImageUrl
                });
            }

            SaveCart(cart);
            TempData["SuccessMessage"] = $"{book.Title} added to cart.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.TotalAmount = cart.Sum(x => x.TotalPrice);
            return View(cart);
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int bookId, int quantity)
        {
            if (quantity <= 0)
            {
                return RedirectToAction("RemoveFromCart", new { bookId });
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.BookId == bookId);
            
            if (item != null)
            {
                item.Quantity = quantity;
                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int bookId)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.BookId == bookId);
            SaveCart(cart);
            TempData["SuccessMessage"] = "Item removed from cart.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index");
            }

            ViewBag.TotalAmount = cart.Sum(x => x.TotalPrice);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string? giftCardCouponCode)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("Index");
            }

            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null)
            {
                return Unauthorized();
            }

            var orderDto = new OrderCreateDTO
            {
                UserId = identityUser.UserId,
                Status = OrderStatus.Pending,
                PaymentStatus = PaymentStatus.Pending,
                Items = cart.Select(x => new OrderItemCreateDTO
                {
                    BookId = x.BookId,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice
                }).ToList(),
                GiftCardCouponCode = giftCardCouponCode
            };

            try
            {
                var orderId = await _orderService.CreateAsync(orderDto);
                
                HttpContext.Session.Remove(CartSessionKey);
                
                TempData["SuccessMessage"] = $"Order #{orderId} created successfully!";
                return RedirectToAction("Details", "MyOrders", new { id = orderId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating order: {ex.Message}";
                ViewBag.TotalAmount = cart.Sum(x => x.TotalPrice);
                return View();
            }
        }
    }
}
