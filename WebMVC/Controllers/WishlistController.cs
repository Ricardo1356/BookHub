using BL.DTOs.Wishlist;
using BL.DTOs.WishlistItem;
using BL.Services.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Models;

namespace WebMVC.Controllers;

[Authorize]
public class WishlistController : Controller
{
    private readonly IBookService _bookService;
    private readonly UserManager<LocalIdentityUser> _userManager;
    private readonly IWishlistService _wishlistService;

    public WishlistController(
        IWishlistService wishlistService,
        IBookService bookService,
        UserManager<LocalIdentityUser> userManager)
    {
        _wishlistService = wishlistService;
        _bookService = bookService;
        _userManager = userManager;
    }

    private async Task<int> GetCurrentUserIdAsync()
    {
        var identityUser = await _userManager.GetUserAsync(User);
        if (identityUser == null) throw new UnauthorizedAccessException("User is not authenticated.");
        return identityUser.UserId;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = await GetCurrentUserIdAsync();
        var wishlists = await _wishlistService.GetAllByUserIdAsync(userId);
        return View(wishlists);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = await GetCurrentUserIdAsync();
        var wishlist = await _wishlistService.GetByIdAsync(id);

        if (wishlist == null) return NotFound();

        if (wishlist.UserId != userId) return Forbid();

        var itemsWithBooks = new List<WishlistItemViewModel>();
        foreach (var item in wishlist.Items)
        {
            var book = await _bookService.GetByIdAsync(item.BookId);
            if (book != null)
                itemsWithBooks.Add(new WishlistItemViewModel
                {
                    Item = item,
                    Book = book
                });
        }

        ViewBag.ItemsWithBooks = itemsWithBooks;
        return View(wishlist);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new WishlistCreateDTO());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WishlistCreateDTO dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            var userId = await GetCurrentUserIdAsync();
            dto.UserId = userId;

            var wishlistId = await _wishlistService.CreateAsync(dto);
            TempData["SuccessMessage"] = $"Wishlist '{dto.Name}' created successfully.";
            return RedirectToAction(nameof(Details), new { id = wishlistId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var userId = await GetCurrentUserIdAsync();
        var wishlist = await _wishlistService.GetByIdAsync(id);

        if (wishlist == null) return NotFound();

        if (wishlist.UserId != userId) return Forbid();

        var updateDto = new WishlistUpdateDTO { Name = wishlist.Name };
        ViewBag.WishlistId = id;
        ViewBag.Wishlist = wishlist;
        return View(updateDto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, WishlistUpdateDTO dto)
    {
        if (!ModelState.IsValid)
        {
            var wishlistInvalid = await _wishlistService.GetByIdAsync(id);
            ViewBag.WishlistId = id;
            ViewBag.Wishlist = wishlistInvalid;
            return View(dto);
        }

        var userId = await GetCurrentUserIdAsync();
        var wishlist = await _wishlistService.GetByIdAsync(id);

        if (wishlist == null || wishlist.UserId != userId) return NotFound();

        var updated = await _wishlistService.UpdateAsync(id, dto);
        if (updated == null) return NotFound();

        TempData["SuccessMessage"] = "Wishlist updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = await GetCurrentUserIdAsync();
        var wishlist = await _wishlistService.GetByIdAsync(id);

        if (wishlist == null) return NotFound();

        if (wishlist.UserId != userId) return Forbid();

        return View(wishlist);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = await GetCurrentUserIdAsync();
        var wishlist = await _wishlistService.GetByIdAsync(id);

        if (wishlist == null || wishlist.UserId != userId) return NotFound();

        var deleted = await _wishlistService.DeleteAsync(id);
        if (deleted)
            TempData["SuccessMessage"] = "Wishlist deleted successfully.";
        else
            TempData["ErrorMessage"] = "Failed to delete wishlist.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AddToWishlist(int bookId, int wishlistId)
    {
        var userId = await GetCurrentUserIdAsync();

        var book = await _bookService.GetByIdAsync(bookId);
        if (book == null) return NotFound();

        var wishlist = await _wishlistService.GetByIdAsync(wishlistId);
        if (wishlist == null || wishlist.UserId != userId)
        {
            TempData["ErrorMessage"] = "Wishlist not found or access denied.";
            return RedirectToAction("Details", "Books", new { id = bookId });
        }

        try
        {
            if (wishlist.Items.Any(x => x.BookId == bookId))
            {
                TempData["InfoMessage"] = $"{book.Title} is already in '{wishlist.Name}'.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var itemDto = new WishlistItemCreateDTO
            {
                BookId = bookId
            };

            await _wishlistService.CreateItemAsync(wishlistId, itemDto);
            TempData["SuccessMessage"] = $"{book.Title} added to '{wishlist.Name}'.";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error adding to wishlist: {ex.Message}";
        }

        return RedirectToAction("Details", "Books", new { id = bookId });
    }

    [HttpPost]
    public async Task<IActionResult> RemoveFromWishlist(int wishlistId, int itemId)
    {
        var userId = await GetCurrentUserIdAsync();

        var wishlist = await _wishlistService.GetByIdAsync(wishlistId);
        if (wishlist == null || wishlist.UserId != userId) return Forbid();

        var removed = await _wishlistService.DeleteItemAsync(wishlistId, itemId);
        if (removed)
            TempData["SuccessMessage"] = "Item removed from wishlist.";
        else
            TempData["ErrorMessage"] = "Failed to remove item from wishlist.";

        return RedirectToAction(nameof(Details), new { id = wishlistId });
    }
}