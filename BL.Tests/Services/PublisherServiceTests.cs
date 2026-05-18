using BL.DTOs.Publisher;
using BL.Services;
using DAL.Models;
using Infrastructure.Repository;
using Microsoft.Extensions.Caching.Memory;
using NSubstitute;
using TestUtilities.Data;

namespace BL.Tests.Services
{
    public class PublisherServiceTests
    {
        private readonly IPublisherRepository _publisherRepositoryMock;
        private readonly PublisherService _publisherService;
        private readonly List<Publisher> _publishers;
        private readonly MemoryCache _memoryCache;

        public PublisherServiceTests()
        {
            _publisherRepositoryMock = Substitute.For<IPublisherRepository>();
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
            _publisherService = new PublisherService(_publisherRepositoryMock, _memoryCache);
            _publishers = TestDataLists.GetPublishers();
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllPublishers()
        {
            // Arrange
            _publisherRepositoryMock.GetAllAsync().Returns(_publishers);

            // Act
            var result = await _publisherService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(_publishers.Count, result.Count);
        }

        [Fact]
        public async Task GetByIdAsync_WhenPublisherExists_ShouldReturnPublisherDTO()
        {
            // Arrange
            var publisher = _publishers.First();
            _publisherRepositoryMock.GetByIdAsync(publisher.Id).Returns(publisher);

            // Act
            var result = await _publisherService.GetByIdAsync(publisher.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(publisher.Id, result.Id);
            Assert.Equal(publisher.Name, result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WhenPublisherDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _publisherRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<Publisher?>(null));

            // Act
            var result = await _publisherService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_WithUniqueName_ShouldReturnNewId()
        {
            // Arrange
            var createDto = new PublisherCreateDTO { Name = "New Publisher" };
            var newPublisher = new Publisher { Id = 99, Name = "New Publisher" };
            _publisherRepositoryMock.ExistsAsync(createDto.Name).Returns(false);
            _publisherRepositoryMock.AddAsync(Arg.Any<Publisher>()).Returns(newPublisher);

            // Act
            var newId = await _publisherService.CreateAsync(createDto);

            // Assert
            Assert.Equal(newPublisher.Id, newId);
            await _publisherRepositoryMock.Received(1).AddAsync(Arg.Is<Publisher>(p => p.Name == createDto.Name));
        }

        [Theory]
        [InlineData(" ")]
        [InlineData("")]
        public async Task CreateAsync_WithEmptyOrWhitespaceName_ShouldThrowArgumentException(string name)
        {
            // Arrange
            var createDto = new PublisherCreateDTO { Name = name };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _publisherService.CreateAsync(createDto));
        }

        [Fact]
        public async Task CreateAsync_WithExistingName_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var existingPublisher = _publishers.First();
            var createDto = new PublisherCreateDTO { Name = existingPublisher.Name };
            _publisherRepositoryMock.ExistsAsync(existingPublisher.Name).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _publisherService.CreateAsync(createDto));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task CreateAsync_WithExistingNameCaseInsensitive_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var existingPublisher = _publishers.First();
            var createDto = new PublisherCreateDTO { Name = existingPublisher.Name.ToUpper() };
            _publisherRepositoryMock.ExistsAsync(createDto.Name).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _publisherService.CreateAsync(createDto));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task UpdateAsync_WhenPublisherExistsAndNameIsUnique_ShouldUpdateAndReturnDTO()
        {
            // Arrange
            var existingPublisher = _publishers.First();
            var updateDto = new PublisherUpdateDTO { Name = "Updated Publisher" };
            _publisherRepositoryMock.GetByIdAsync(existingPublisher.Id).Returns(existingPublisher);
            _publisherRepositoryMock.ExistsAsync(existingPublisher.Id, updateDto.Name).Returns(false);
            _publisherRepositoryMock.UpdateAsync(Arg.Any<Publisher>()).Returns(x => x.Arg<Publisher>());

            // Act
            var result = await _publisherService.UpdateAsync(existingPublisher.Id, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(updateDto.Name, result.Name);
            await _publisherRepositoryMock.Received(1).UpdateAsync(Arg.Is<Publisher>(p => p.Name == updateDto.Name));
        }

        [Fact]
        public async Task UpdateAsync_WhenPublisherDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var updateDto = new PublisherUpdateDTO { Name = "New Name" };
            _publisherRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<Publisher?>(null));

            // Act
            var result = await _publisherService.UpdateAsync(999, updateDto);

            // Assert
            Assert.Null(result);
            await _publisherRepositoryMock.DidNotReceive().UpdateAsync(Arg.Any<Publisher>());
        }

        [Fact]
        public async Task UpdateAsync_WhenNameAlreadyExistsOnAnotherPublisher_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var publisherToUpdate = _publishers.First();
            var otherPublisher = _publishers.Last();
            var updateDto = new PublisherUpdateDTO { Name = otherPublisher.Name };
            _publisherRepositoryMock.GetByIdAsync(publisherToUpdate.Id).Returns(publisherToUpdate);
            _publisherRepositoryMock.ExistsAsync(publisherToUpdate.Id, otherPublisher.Name).Returns(true);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _publisherService.UpdateAsync(publisherToUpdate.Id, updateDto));
            Assert.Contains("already exists", exception.Message);
        }

        [Fact]
        public async Task DeleteAsync_WhenPublisherExists_ShouldReturnTrue()
        {
            // Arrange
            var publisher = _publishers.First();
            _publisherRepositoryMock.ExistsAsync(publisher.Id).Returns(true);

            // Act
            var result = await _publisherService.DeleteAsync(publisher.Id);

            // Assert
            Assert.True(result);
            await _publisherRepositoryMock.Received(1).DeleteAsync(publisher.Id);
        }

        [Fact]
        public async Task DeleteAsync_WhenPublisherDoesNotExist_ShouldReturnFalse()
        {
            // Arrange
            _publisherRepositoryMock.ExistsAsync(999).Returns(false);

            // Act
            var result = await _publisherService.DeleteAsync(999);

            // Assert
            Assert.False(result);
            await _publisherRepositoryMock.DidNotReceive().DeleteAsync(Arg.Any<int>());
        }
    }
}
