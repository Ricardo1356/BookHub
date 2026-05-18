using BL.Common;
using BL.DTOs.Book;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace BL.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IPublisherRepository _publisherRepository;
        private readonly IAuditBookRepository _auditBookRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<LocalIdentityUser> _userManager;
        private readonly IFileService _fileService;
        public BookService(
            IHttpContextAccessor httpContextAccessor,
            IBookRepository bookRepository,
            IAuthorRepository authorRepository,
            IGenreRepository genreRepository,
            IPublisherRepository publisherRepository,
            IAuditBookRepository auditBookRepository,
            UserManager<LocalIdentityUser> userManager,
            IFileService fileService)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _genreRepository = genreRepository;
            _publisherRepository = publisherRepository;
            _auditBookRepository = auditBookRepository;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _fileService = fileService;
        }

        public async Task<BookDTO?> GetByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            return book?.Adapt<BookDTO>();
        }

        public async Task<List<BookDTO>> GetAllAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.Adapt<List<BookDTO>>();
        }

        public async Task<PagedResult<BookDTO>> GetFilteredAsync(BookFilterDto? filter, int pageNumber, int pageSize)
        {
            (IEnumerable<Book> items, int totalCount) = await _bookRepository.GetFilteredAsync(
                filter?.PublisherIds,
                filter?.AuthorIds,
                filter?.GenreIds,
                filter?.Search,
                pageNumber,
                pageSize);

            return new PagedResult<BookDTO>
            {
                Items = items.Adapt<List<BookDTO>>(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        private async Task<int> GetCurrentEditorIdAsync()
        {
            var identityUser = await _userManager.GetUserAsync(_httpContextAccessor.HttpContext?.User);
            if (identityUser == null)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            return identityUser.UserId;
        }

        public async Task<int> CreateAsync(BookCreateDTO dto)
        {
            if (!await _authorRepository.ExistsAsync(dto.AuthorId))
            {
                throw new ArgumentException($"Author with id {dto.AuthorId} not found");
            }

            if (!await _genreRepository.ExistsAsync(dto.PrimaryGenreId))
            {
                throw new ArgumentException($"Genre with id {dto.PrimaryGenreId} not found");
            }

            if (!await _publisherRepository.ExistsAsync(dto.PublisherId))
            {
                throw new ArgumentException($"Publisher with id {dto.PublisherId} not found");
            }

            if (!dto.GenreIds.Contains(dto.PrimaryGenreId))
            {
                throw new ArgumentException("PrimaryGenreId must be included in GenreIds");
            }

            var book = dto.Adapt<Book>();
            book.Genres = dto.GenreIds.Select(genreId => new BookGenre
            {
                Book = book,
                GenreId = genreId,
                IsPrimary = genreId == dto.PrimaryGenreId
            }).ToList();
            book.Status = DAL.Enums.BookStatus.Active;
            book.CoverImageUrl = await _fileService.SaveAsync(dto.CoverImage);
            var createdBook = await _bookRepository.AddAsync(book);
            
            var audit = new AuditBook
            {
                BookId = createdBook.Id,
                EditorId = await GetCurrentEditorIdAsync(),
                EditCount = 0
            };
            await _auditBookRepository.AddAsync(audit);
            
            return createdBook.Id;
        }

        public async Task<BookDTO?> UpdateAsync(int id, BookUpdateDTO dto)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
            {
                return null;
            }
            var image = book.CoverImageUrl;
            dto.Adapt(book);
            if (dto.CoverImage != null)
            {
                image = await _fileService.SaveAsync(dto.CoverImage);
            }
            book.CoverImageUrl = image;

            var updatedBook = await _bookRepository.UpdateAsync(book);
            
            var audit = await _auditBookRepository.GetOrCreateByBookIdAsync(updatedBook.Id);
            audit.EditorId = await GetCurrentEditorIdAsync();
            audit.EditCount += 1;
            await _auditBookRepository.UpdateAsync(audit);
            
            return updatedBook.Adapt<BookDTO>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
            {
                return false;
            }
            await _bookRepository.DeleteBook(book);
            return true;
        }
    }
}