using BL.DTOs.Book;
using BL.Services;
using DAL.Enums;
using DAL.Models;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using TestUtilities.Data;

namespace BL.Tests.Services
{
    public class BookServiceTests
    {
        private readonly IHttpContextAccessor _httpContextAccessorMock;
        private readonly IBookRepository _bookRepositoryMock;
        private readonly IAuthorRepository _authorRepositoryMock;
        private readonly IGenreRepository _genreRepositoryMock;
        private readonly IPublisherRepository _publisherRepositoryMock;
        private readonly IUserRepository _userRepositoryMock;
        private readonly BookService _bookService;
        private readonly UserManager<LocalIdentityUser> _userManagerMock;
        private readonly FileService _fileService;
        private readonly IAuditBookRepository _auditBookRepositoryMock;
        
        public BookServiceTests()
        {
            _bookRepositoryMock = Substitute.For<IBookRepository>();
            _authorRepositoryMock = Substitute.For<IAuthorRepository>();
            _genreRepositoryMock = Substitute.For<IGenreRepository>();
            _publisherRepositoryMock = Substitute.For<IPublisherRepository>();
            _userRepositoryMock = Substitute.For<IUserRepository>();
            _auditBookRepositoryMock = Substitute.For<IAuditBookRepository>();
            _httpContextAccessorMock = Substitute.For<IHttpContextAccessor>();
            _userManagerMock = Substitute.For<UserManager<LocalIdentityUser>>(
                Substitute.For<IUserStore<LocalIdentityUser>>(),
                null, null, null, null, null, null, null, null);


            _bookService = new BookService(
                _httpContextAccessorMock,
                _bookRepositoryMock,
                _authorRepositoryMock,
                _genreRepositoryMock,
                _publisherRepositoryMock,
                _auditBookRepositoryMock,
                _userManagerMock,
                _fileService
            );
        }

        [Fact]
        public async Task GetByIdAsync_WhenBookExists_ShouldReturnBookDTO()
        {
            // Arrange
            var book = TestDataHelper.CreateTestBook([1,2,3], 1, "The Great Gatsby");
            _bookRepositoryMock.GetByIdAsync(1).Returns(Task.FromResult<Book?>(book));

            // Act
            var result = await _bookService.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("The Great Gatsby", result.Title);
        }

        [Fact]
        public async Task GetByIdAsync_WhenBookDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _bookRepositoryMock.GetByIdAsync(99).Returns(Task.FromResult<Book?>(null));

            // Act
            var result = await _bookService.GetByIdAsync(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllBooks()
        {
            // Arrange
            var books = new List<Book>
            {
                TestDataHelper.CreateTestBook([1,2,3], 1, "Book 1"),
                TestDataHelper.CreateTestBook([1,2,3], 2, "Book 2")
            };
            _bookRepositoryMock.GetAllAsync().Returns(books);

            // Act
            var result = await _bookService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetAllAsync_WithFilterAndPagination_ShouldReturnPagedResult()
        {
            // Arrange
            var filter = new BookFilterDto { Search = "Test" };
            var books = new List<Book> { TestDataHelper.CreateTestBook([1, 2, 3],1, "A Test Book") };
            var pagedTuple = (Items: (IEnumerable<Book>)books, TotalCount: 1);

            _bookRepositoryMock.GetFilteredAsync(filter.PublisherIds, filter.AuthorIds, filter.GenreIds, filter.Search, 1, 10)
                .Returns(pagedTuple);

            // Act
            var result = await _bookService.GetFilteredAsync(filter, 1, 10);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
            Assert.Equal("A Test Book", result.Items.First().Title);
        }

        //[Fact]
        //public async Task CreateAsync_WithValidData_ShouldReturnNewId()
        //{
        //    // Arrange
        //    var createDto = new BookCreateDTO { Title = "New Book", AuthorId = 1, PrimaryGenreId = 1, PublisherId = 1, GenreIds = new List<int> { 1 } };
        //    _authorRepositoryMock.ExistsAsync(1).Returns(true);
        //    _genreRepositoryMock.ExistsAsync(1).Returns(true);
        //    _publisherRepositoryMock.ExistsAsync(1).Returns(true);

        //    var newBook = TestDataHelper.CreateTestBook([1, 2, 3], 123, "New Book");
        //    _bookRepositoryMock.AddAsync(Arg.Any<Book>()).Returns(newBook);

        //    // Act
        //    var newId = await _bookService.CreateAsync(createDto);

        //    // Assert
        //    Assert.Equal(123, newId);
        //    await _bookRepositoryMock.Received(1).AddAsync(Arg.Is<Book>(b => b.Title == "New Book"));
        //}

        [Theory]
        [InlineData(false, true, true, "Author")]
        [InlineData(true, false, true, "Genre")]
        [InlineData(true, true, false, "Publisher")]
        public async Task CreateAsync_WhenDependencyDoesNotExist_ShouldThrowArgumentException(
            bool authorExists, bool genreExists, bool publisherExists, string missingEntity)
        {
            // Arrange
            var createDto = new BookCreateDTO { AuthorId = 1, PrimaryGenreId = 1, PublisherId = 1 };
            _authorRepositoryMock.ExistsAsync(1).Returns(authorExists);
            _genreRepositoryMock.ExistsAsync(1).Returns(genreExists);
            _publisherRepositoryMock.ExistsAsync(1).Returns(publisherExists);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(
                () => _bookService.CreateAsync(createDto)
            );
            Assert.Contains($"{missingEntity} with id 1 not found", exception.Message);
        }

        //[Fact]
        //public async Task UpdateAsync_WhenBookExists_ShouldUpdateAndReturnDTO()
        //{
        //    // Arrange
        //    var existingBook = TestDataHelper.CreateTestBook([1, 2, 3],1, "Old Title");
        //    var updateDto = new BookUpdateDTO { Title = "New Title", EditorId = 1 };
        //    _bookRepositoryMock.GetByIdAsync(1).Returns(existingBook);
        //    _bookRepositoryMock.UpdateAsync(Arg.Any<Book>()).Returns(x => x.Arg<Book>()); // Return the same book that was passed in

        //    // Act
        //    var result = await _bookService.UpdateAsync(1, updateDto);

        //    // Assert
        //    Assert.NotNull(result);
        //    Assert.Equal("New Title", result.Title);
        //    await _bookRepositoryMock.Received(1).UpdateAsync(Arg.Is<Book>(b => b.Title == "New Title"));
        //}

        [Fact]
        public async Task UpdateAsync_WhenBookDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var updateDto = new BookUpdateDTO { Title = "New Title", EditorId = 1 };
            _bookRepositoryMock.GetByIdAsync(99).Returns(Task.FromResult<Book?>(null));

            // Act
            var result = await _bookService.UpdateAsync(99, updateDto);

            // Assert
            Assert.Null(result);
            await _bookRepositoryMock.DidNotReceive().UpdateAsync(Arg.Any<Book>());
        }

        //[Fact]
        //public async Task DeleteAsync_WhenBookExists_ShouldReturnTrue()
        //{
        //    // Arrange
        //    var book = new Book { Id = 1, Title = "title", Description = "description", Status = BookStatus.Active };
        //    _bookRepositoryMock.GetByIdAsync(1).Returns(Task.FromResult(book));
        //    _bookRepositoryMock.ExistsAsync(1).Returns(true);

        //    // Act
        //    var result = await _bookService.DeleteAsync(1);

        //    // Assert
        //    Assert.True(result);
        //    Assert.Equal(BookStatus.Deleted, book.Status);
        //    await _bookRepositoryMock.Received(1).UpdateAsync(book);
        //}

        [Fact]
        public async Task DeleteAsync_WhenBookDoesNotExist_ShouldReturnFalse()
        {
            // Arrange
            _bookRepositoryMock.ExistsAsync(99).Returns(false);

            // Act
            var result = await _bookService.DeleteAsync(99);

            // Assert
            Assert.False(result);
            await _bookRepositoryMock.DidNotReceive().DeleteAsync(Arg.Any<int>());
        }
    }
}