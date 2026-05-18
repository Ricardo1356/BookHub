using BL.DTOs.Book;
using BL.Services;
using BL.Services.Interfaces;
using DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Controllers
{
    public class BooksController(
        IBookService _bookService, 
        IGenreService _genreService, 
        IAuthorService _authorService,
        IPublisherService _publisherService,
        ISearchService _searchService
        ) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] BookFilterDto filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 12)
        {
            var result = await _bookService.GetFilteredAsync(filter, pageNumber, pageSize);
            result.Items = result.Items
                .Where(b => (int)b.Status == 0)
                .ToList();
            
            ViewBag.CurrentPage = pageNumber;
            ViewBag.PageSize = pageSize;
            
            var authors = await _authorService.GetAllAsync();
            var publishers = await _publisherService.GetAllAsync();
            var genres = await _genreService.GetAllAsync();

            ViewBag.Authors = authors;
            ViewBag.Publishers = publishers;
            ViewBag.Genres = genres;
            ViewBag.Filter = filter;
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Suggestions(string query)
        {
            var suggestions = await _searchService.GetSuggestionsAsync(query);
            return Json(suggestions);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var bookDto = await _bookService.GetByIdAsync(id);

            if (bookDto == null)
            {
                return NotFound();
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var userManager = HttpContext.RequestServices.GetRequiredService<UserManager<DAL.Models.LocalIdentityUser>>();
                var wishlistService = HttpContext.RequestServices.GetRequiredService<IWishlistService>();
                var ratingService = HttpContext.RequestServices.GetRequiredService<IRatingService>();
                
                var identityUser = await userManager.GetUserAsync(User);
                if (identityUser != null)
                {
                    var wishlists = await wishlistService.GetAllByUserIdAsync(identityUser.UserId);
                    ViewBag.Wishlists = wishlists;
                    
                    var userRating = await ratingService.GetByUserAndBookAsync(identityUser.UserId, id);
                    ViewBag.UserRating = userRating;
                }
            }

            var ratingServiceForBook = HttpContext.RequestServices.GetRequiredService<IRatingService>();
            var ratings = await ratingServiceForBook.GetByBookIdAsync(id);
            ViewBag.Ratings = ratings;
            
            if (ratings.Any())
            {
                ViewBag.AverageRating = ratings.Average(r => r.Score);
                ViewBag.RatingCount = ratings.Count;
            }
            else
            {
                ViewBag.AverageRating = 0;
                ViewBag.RatingCount = 0;
            }

            return View(bookDto);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            var authors = await _authorService.GetAllAsync();
            var publishers = await _publisherService.GetAllAsync();
            var genres = await _genreService.GetAllAsync();

            ViewBag.Authors = new SelectList(authors.Select(a => new {
                a.Id,
                FullName = $"{a.FirstName} {a.LastName}"
            }), "Id", "FullName");
            ViewBag.Publishers = new SelectList(publishers, "Id", "Name");
            ViewBag.Genres = new SelectList(genres, "Id", "Name");
            return View(new BookCreateDTO());
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(BookCreateDTO bookDto)
        {
            if (!ModelState.IsValid)
            {
                var authors = await _authorService.GetAllAsync();
                var publishers = await _publisherService.GetAllAsync();
                var genres = await _genreService.GetAllAsync();

                ViewBag.Authors = new SelectList(authors.Select(a => new { a.Id, FullName = $"{a.FirstName} {a.LastName}" }), "Id", "FullName");
                ViewBag.Publishers = new SelectList(publishers, "Id", "Name");
                ViewBag.Genres = new SelectList(genres, "Id", "Name");

                return View(bookDto);
            }
            else
            {
                var createdBookId = await _bookService.CreateAsync(bookDto);
                TempData["SuccessMessage"] = $"Book created successfully with ID: {createdBookId}";
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var bookDetail = await _bookService.GetByIdAsync(id);
            if (bookDetail == null)
            {
                return NotFound();
            }
            var authors = await _authorService.GetAllAsync();
            var publishers = await _publisherService.GetAllAsync();
            var genres = await _genreService.GetAllAsync();

            ViewBag.Authors = new SelectList(authors.Select(a => new { a.Id, FullName = $"{a.FirstName} {a.LastName}" }), "Id", "FullName");
            ViewBag.Publishers = new SelectList(publishers, "Id", "Name");
            ViewBag.Genres = new SelectList(genres, "Id", "Name");

            var editModel = bookDetail.Adapt<BookUpdateDTO>();
            editModel.GenreIds = bookDetail.Genres.Select(g => g.Genre.Id).ToList();
            editModel.PrimaryGenreId = bookDetail.Genres.FirstOrDefault(g => g.IsPrimary)?.Genre.Id;
            editModel.CoverImageUrl = bookDetail.CoverImageUrl;
            editModel.Status = bookDetail.Status;
            return View(editModel);
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBook(BookUpdateDTO bookDto)
        {
            if (!ModelState.IsValid)
            {
                var authors = await _authorService.GetAllAsync();
                var publishers = await _publisherService.GetAllAsync();
                var genres = await _genreService.GetAllAsync();

                ViewBag.Authors = new SelectList(authors.Select(a => new { a.Id, FullName = $"{a.FirstName} {a.LastName}" }), "Id", "FullName");
                ViewBag.Publishers = new SelectList(publishers, "Id", "Name");
                ViewBag.Genres = new SelectList(genres, "Id", "Name");

                return View("Update", bookDto);
            }

            var updated = await _bookService.UpdateAsync(bookDto.Id, bookDto);
            if (updated == null)
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var bookDetail = await _bookService.GetByIdAsync(id);
            if (bookDetail == null)
            {
                return NotFound();
            }

            return View(bookDetail);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _bookService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }
            return RedirectToAction("Index", "Books");
        }
    }
}
