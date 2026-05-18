using BL.DTOs.Author;
using BL.Services;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;
using TestUtilities.Data;

namespace BL.Tests.Services
{
    public class AuthorServiceTests
    {
        private readonly IAuthorRepository _authorRepositoryMock;
        private readonly AuthorService _authorService;
        private readonly List<Author> _authors;
        private readonly MemoryCache _memoryCache;

        public AuthorServiceTests()
        {
            _authorRepositoryMock = Substitute.For<IAuthorRepository>();
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
            _authorService = new AuthorService(_authorRepositoryMock, _memoryCache);
            _authors = TestDataLists.GetAuthors();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllAuthors()
        {
            // Arrange
            _authorRepositoryMock.GetAllAsync().Returns(_authors);

            // Act
            var result = await _authorService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(_authors.Count, result.Count);
        }

        [Fact]
        public async Task GetByIdAsync_WhenAuthorExists_ShouldReturnAuthorDTO()
        {
            // Arrange
            var author = _authors.First();
            _authorRepositoryMock.GetByIdAsync(author.Id).Returns(author);

            // Act
            var result = await _authorService.GetByIdAsync(author.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(author.Id, result.Id);
            Assert.Equal(author.FirstName, result.FirstName);
        }

        [Fact]
        public async Task GetByIdAsync_WhenAuthorDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _authorRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<Author?>(null));

            // Act
            var result = await _authorService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_WithUniqueName_ShouldReturnNewId()
        {
            // Arrange
            var createDto = new AuthorCreateDTO { FirstName = "New", LastName = "Author" };
            var newAuthor = createDto.Adapt<Author>();
            _authorRepositoryMock.ExistsAsync(createDto.FirstName, createDto.LastName).Returns(false);
            _authorRepositoryMock.AddAsync(Arg.Any<Author>()).Returns(newAuthor);

            // Act
            var newId = await _authorService.CreateAsync(createDto);

            // Assert
            Assert.Equal(newAuthor.Id, newId);
            await _authorRepositoryMock.Received(1).AddAsync(Arg.Is<Author>(a => a.FirstName == createDto.FirstName && a.LastName == createDto.LastName));
        }

        [Theory]
        [InlineData(" ", "Orwell")]
        [InlineData("George", " ")]
        [InlineData("", "Orwell")]
        [InlineData("George", "")]
        public async Task CreateAsync_WithEmptyOrWhitespaceName_ShouldThrowArgumentException(string firstName, string lastName)
        {
            // Arrange
            var createDto = new AuthorCreateDTO { FirstName = firstName, LastName = lastName };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _authorService.CreateAsync(createDto));
        }

        [Fact]
        public async Task CreateAsync_WithExistingName_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var existingAuthor = _authors.First();
            var createDto = new AuthorCreateDTO { FirstName = existingAuthor.FirstName, LastName = existingAuthor.LastName };
            _authorRepositoryMock.ExistsAsync(existingAuthor.FirstName, existingAuthor.LastName).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _authorService.CreateAsync(createDto));
            Assert.Contains("already exists", exception.Message);
        }
        
        [Fact]
        public async Task CreateAsync_WithExistingNameCaseInsensitive_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var existingAuthor = _authors.First();
            var createDto = new AuthorCreateDTO { FirstName = existingAuthor.FirstName.ToUpper(), LastName = existingAuthor.LastName.ToUpper() };
            _authorRepositoryMock.ExistsAsync(createDto.FirstName, createDto.LastName).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _authorService.CreateAsync(createDto));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WhenAuthorExistsAndNameIsUnique_ShouldUpdateAndReturnDTO()
        {
            // Arrange
            var existingAuthor = _authors.First();
            var updateDto = new AuthorUpdateDTO { FirstName = "Updated", LastName = "Author" };
            _authorRepositoryMock.GetByIdAsync(existingAuthor.Id).Returns(existingAuthor);
            _authorRepositoryMock.ExistsAsync(existingAuthor.Id, updateDto.FirstName, updateDto.LastName).Returns(false);
            _authorRepositoryMock.UpdateAsync(Arg.Any<Author>()).Returns(x => x.Arg<Author>());

            // Act
            var result = await _authorService.UpdateAsync(existingAuthor.Id, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(updateDto.FirstName, result.FirstName);
            Assert.Equal(updateDto.LastName, result.LastName);
            await _authorRepositoryMock.Received(1).UpdateAsync(Arg.Is<Author>(a => a.FirstName == updateDto.FirstName && a.LastName == updateDto.LastName));
        }

        [Fact]
        public async Task UpdateAsync_WhenAuthorDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var updateDto = new AuthorUpdateDTO { FirstName = "New" };
            _authorRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<Author?>(null));

            // Act
            var result = await _authorService.UpdateAsync(999, updateDto);

            // Assert
            Assert.Null(result);
            await _authorRepositoryMock.DidNotReceive().UpdateAsync(Arg.Any<Author>());
        }

        [Fact]
        public async Task UpdateAsync_WhenNameAlreadyExistsOnAnotherAuthor_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var authorToUpdate = _authors.First();
            var otherAuthor = _authors.Last();
            var updateDto = new AuthorUpdateDTO { FirstName = otherAuthor.FirstName, LastName = otherAuthor.LastName };
            _authorRepositoryMock.GetByIdAsync(authorToUpdate.Id).Returns(authorToUpdate);
            _authorRepositoryMock.ExistsAsync(authorToUpdate.Id, otherAuthor.FirstName, otherAuthor.LastName).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _authorService.UpdateAsync(authorToUpdate.Id, updateDto));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task DeleteAsync_WhenAuthorExists_ShouldReturnTrue()
        {
            // Arrange
            var author = _authors.First();
            _authorRepositoryMock.ExistsAsync(author.Id).Returns(true);

            // Act
            var result = await _authorService.DeleteAsync(author.Id);

            // Assert
            Assert.True(result);
            await _authorRepositoryMock.Received(1).DeleteAsync(author.Id);
        }

        [Fact]
        public async Task DeleteAsync_WhenAuthorDoesNotExist_ShouldReturnFalse()
        {
            // Arrange
            _authorRepositoryMock.ExistsAsync(999).Returns(false);

            // Act
            var result = await _authorService.DeleteAsync(999);

            // Assert
            Assert.False(result);
            await _authorRepositoryMock.DidNotReceive().DeleteAsync(Arg.Any<int>());
        }
    }
}
