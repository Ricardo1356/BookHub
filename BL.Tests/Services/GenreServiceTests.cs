using BL.DTOs.Genre;
using BL.Services;
using DAL.Models;
using Infrastructure.Repository;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;
using TestUtilities.Data;

namespace BL.Tests.Services
{
    public class GenreServiceTests
    {
        private readonly IGenreRepository _genreRepositoryMock;
        private readonly GenreService _genreService;
        private readonly List<Genre> _genres;
        private readonly MemoryCache _memoryCache;

        public GenreServiceTests()
        {
            _genreRepositoryMock = Substitute.For<IGenreRepository>();
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
            _genreService = new GenreService(_genreRepositoryMock, _memoryCache);
            _genres = TestDataLists.GetGenres();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllGenres()
        {
            // Arrange
            _genreRepositoryMock.GetAllAsync().Returns(_genres);

            // Act
            var result = await _genreService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(_genres.Count, result.Count);
        }

        [Fact]
        public async Task GetByIdAsync_WhenGenreExists_ShouldReturnGenreDTO()
        {
            // Arrange
            var genre = _genres.First();
            _genreRepositoryMock.GetByIdAsync(genre.Id).Returns(genre);

            // Act
            var result = await _genreService.GetByIdAsync(genre.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(genre.Id, result.Id);
            Assert.Equal(genre.Name, result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WhenGenreDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _genreRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<Genre?>(null));

            // Act
            var result = await _genreService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_WithUniqueName_ShouldReturnNewId()
        {
            // Arrange
            var createDto = new GenreCreateDTO { Name = "Historical Fiction" };
            var newGenre = new Genre { Id = 99, Name = "Historical Fiction" };
            _genreRepositoryMock.ExistsAsync(createDto.Name).Returns(false);
            _genreRepositoryMock.AddAsync(Arg.Any<Genre>()).Returns(newGenre);

            // Act
            var newId = await _genreService.CreateAsync(createDto);

            // Assert
            Assert.Equal(newGenre.Id, newId);
            await _genreRepositoryMock.Received(1).AddAsync(Arg.Is<Genre>(g => g.Name == createDto.Name));
        }

        [Theory]
        [InlineData(" ")]
        [InlineData("")]
        public async Task CreateAsync_WithEmptyOrWhitespaceName_ShouldThrowArgumentException(string name)
        {
            // Arrange
            var createDto = new GenreCreateDTO { Name = name };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _genreService.CreateAsync(createDto));
        }

        [Fact]
        public async Task CreateAsync_WithExistingName_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var existingGenre = _genres.First();
            var createDto = new GenreCreateDTO { Name = existingGenre.Name };
            _genreRepositoryMock.ExistsAsync(existingGenre.Name).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _genreService.CreateAsync(createDto));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task CreateAsync_WithExistingNameCaseInsensitive_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var existingGenre = _genres.First();
            var createDto = new GenreCreateDTO { Name = existingGenre.Name.ToUpper() };
            _genreRepositoryMock.ExistsAsync(createDto.Name).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _genreService.CreateAsync(createDto));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WhenGenreExistsAndNameIsUnique_ShouldUpdateAndReturnDTO()
        {
            // Arrange
            var existingGenre = _genres.First();
            var updateDto = new GenreUpdateDTO { Name = "Updated Genre" };
            _genreRepositoryMock.GetByIdAsync(existingGenre.Id).Returns(existingGenre);
            _genreRepositoryMock.ExistsAsync(existingGenre.Id, updateDto.Name).Returns(false);
            _genreRepositoryMock.UpdateAsync(Arg.Any<Genre>()).Returns(x => x.Arg<Genre>());

            // Act
            var result = await _genreService.UpdateAsync(existingGenre.Id, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(updateDto.Name, result.Name);
            await _genreRepositoryMock.Received(1).UpdateAsync(Arg.Is<Genre>(g => g.Name == updateDto.Name));
        }

        [Fact]
        public async Task UpdateAsync_WhenGenreDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var updateDto = new GenreUpdateDTO { Name = "New Name" };
            _genreRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<Genre?>(null));

            // Act
            var result = await _genreService.UpdateAsync(999, updateDto);

            // Assert
            Assert.Null(result);
            await _genreRepositoryMock.DidNotReceive().UpdateAsync(Arg.Any<Genre>());
        }

        [Fact]
        public async Task UpdateAsync_WhenNameAlreadyExistsOnAnotherGenre_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var genreToUpdate = _genres.First();
            var otherGenre = _genres.Last();
            var updateDto = new GenreUpdateDTO { Name = otherGenre.Name };
            _genreRepositoryMock.GetByIdAsync(genreToUpdate.Id).Returns(genreToUpdate);
            _genreRepositoryMock.ExistsAsync(genreToUpdate.Id, otherGenre.Name).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _genreService.UpdateAsync(genreToUpdate.Id, updateDto));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task DeleteAsync_WhenGenreExists_ShouldReturnTrue()
        {
            // Arrange
            var genre = _genres.First();
            _genreRepositoryMock.ExistsAsync(genre.Id).Returns(true);

            // Act
            var result = await _genreService.DeleteAsync(genre.Id);

            // Assert
            Assert.True(result);
            await _genreRepositoryMock.Received(1).DeleteAsync(genre.Id);
        }

        [Fact]
        public async Task DeleteAsync_WhenGenreDoesNotExist_ShouldReturnFalse()
        {
            // Arrange
            _genreRepositoryMock.ExistsAsync(999).Returns(false);

            // Act
            var result = await _genreService.DeleteAsync(999);

            // Assert
            Assert.False(result);
            await _genreRepositoryMock.DidNotReceive().DeleteAsync(Arg.Any<int>());
        }
    }
}