using BL.DTOs.Book;
using BL.Services.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooksFiltered([FromQuery] BookFilterDto filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _bookService.GetFilteredAsync(filter, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            var bookDto = await _bookService.GetByIdAsync(id);

            if (bookDto == null)
            {
                return NotFound();
            }

            return Ok(bookDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(BookCreateDTO bookDto)
        {
            try
            {
                var createdBook = await _bookService.CreateAsync(bookDto);
                return Ok(createdBook);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookUpdateDTO bookDto)
        {
            var updated = await _bookService.UpdateAsync(id, bookDto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var deleted = await _bookService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
