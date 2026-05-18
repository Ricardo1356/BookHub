using BL.DTOs.Rating;
using BL.Services;
using DAL.Models;
using Infrastructure.Repository;
using NSubstitute;
using TestUtilities.Data;

namespace BL.Tests.Services
{
    public class RatingServiceTests
    {
        private readonly IRatingRepository _ratingRepositoryMock;
        private readonly RatingService _ratingService;

        public RatingServiceTests()
        {
            _ratingRepositoryMock = Substitute.For<IRatingRepository>();
            _ratingService = new RatingService(_ratingRepositoryMock);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllRatings()
        {
            // Arrange
            var ratings = new List<Rating>
            {
                TestDataHelper.CreateTestRating(1, 1, 1, 5, "Great book!"),
                TestDataHelper.CreateTestRating(2, 2, 1, 4, "Good read"),
                TestDataHelper.CreateTestRating(3, 1, 2, 5)
            };
            _ratingRepositoryMock.GetAllAsync().Returns(ratings);

            // Act
            var result = await _ratingService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
        }

        [Fact]
        public async Task GetAllAsync_WithFilterAndPagination_ShouldReturnPagedResult()
        {
            // Arrange
            var filter = new RatingFilterDto { UserIds = new List<int> { 1 }, MinScore = 4 };
            var ratings = new List<Rating> { TestDataHelper.CreateTestRating(1, 1, 1, 5, "Great book!") };
            var pagedTuple = (Items: (IEnumerable<Rating>)ratings, TotalCount: 1);

            _ratingRepositoryMock.GetFilteredAsync(
                filter.UserIds,
                filter.BookIds,
                filter.MinScore,
                filter.MaxScore,
                1,
                20)
                .Returns(pagedTuple);

            // Act
            var result = await _ratingService.GetFilteredAsync(filter, 1, 20);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
            Assert.Equal(5, result.Items.First().Score);
            Assert.Equal(1, result.PageNumber);
            Assert.Equal(20, result.PageSize);
        }

        [Fact]
        public async Task GetAllAsync_WithNullFilter_ShouldReturnPagedResult()
        {
            // Arrange
            var ratings = new List<Rating>
            {
                TestDataHelper.CreateTestRating(1, 1, 1, 5),
                TestDataHelper.CreateTestRating(2, 2, 1, 4)
            };
            var pagedTuple = (Items: (IEnumerable<Rating>)ratings, TotalCount: 2);

            _ratingRepositoryMock.GetFilteredAsync(
                null,
                null,
                null,
                null,
                1,
                20)
                .Returns(pagedTuple);

            // Act
            var result = await _ratingService.GetFilteredAsync(null, 1, 20);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task GetByIdAsync_WhenRatingExists_ShouldReturnRatingDTO()
        {
            // Arrange
            var rating = TestDataHelper.CreateTestRating(1, 1, 1, 5, "Great book!");
            _ratingRepositoryMock.GetByIdAsync(1).Returns(rating);

            // Act
            var result = await _ratingService.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(1, result.UserId);
            Assert.Equal(1, result.BookId);
            Assert.Equal(5, result.Score);
            Assert.Equal("Great book!", result.Comment);
        }

        [Fact]
        public async Task GetByIdAsync_WhenRatingDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _ratingRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<Rating?>(null));

            // Act
            var result = await _ratingService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_WithValidData_ShouldReturnNewId()
        {
            // Arrange
            var createDto = new RatingCreateDTO { UserId = 1, BookId = 1, Score = 5, Comment = "Great book!" };
            var newRating = TestDataHelper.CreateTestRating(123, 1, 1, 5, "Great book!");
            _ratingRepositoryMock.AddAsync(Arg.Any<Rating>()).Returns(newRating);

            // Act
            var newId = await _ratingService.CreateAsync(createDto);

            // Assert
            Assert.Equal(123, newId);
            await _ratingRepositoryMock.Received(1).AddAsync(Arg.Is<Rating>(r =>
                r.UserId == createDto.UserId &&
                r.BookId == createDto.BookId &&
                r.Score == createDto.Score &&
                r.Comment == createDto.Comment));
        }

        [Fact]
        public async Task CreateAsync_WithNullComment_ShouldReturnNewId()
        {
            // Arrange
            var createDto = new RatingCreateDTO { UserId = 1, BookId = 1, Score = 4, Comment = null };
            var newRating = TestDataHelper.CreateTestRating(123, 1, 1, 4, null);
            _ratingRepositoryMock.AddAsync(Arg.Any<Rating>()).Returns(newRating);

            // Act
            var newId = await _ratingService.CreateAsync(createDto);

            // Assert
            Assert.Equal(123, newId);
            await _ratingRepositoryMock.Received(1).AddAsync(Arg.Is<Rating>(r =>
                r.UserId == createDto.UserId &&
                r.BookId == createDto.BookId &&
                r.Score == createDto.Score &&
                r.Comment == null));
        }

        [Fact]
        public async Task UpdateAsync_WhenRatingExists_ShouldUpdateAndReturnDTO()
        {
            // Arrange
            var existingRating = TestDataHelper.CreateTestRating(1, 1, 1, 3, "Old comment");
            var updateDto = new RatingUpdateDTO { Score = 5, Comment = "Updated comment" };
            _ratingRepositoryMock.GetByIdAsync(1).Returns(existingRating);
            _ratingRepositoryMock.UpdateAsync(Arg.Any<Rating>()).Returns(x => x.Arg<Rating>());

            // Act
            var result = await _ratingService.UpdateAsync(1, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.Score);
            Assert.Equal("Updated comment", result.Comment);
            await _ratingRepositoryMock.Received(1).UpdateAsync(Arg.Is<Rating>(r => r.Score == 5 && r.Comment == "Updated comment"));
        }

        [Fact]
        public async Task UpdateAsync_WhenRatingDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var updateDto = new RatingUpdateDTO { Score = 5 };
            _ratingRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<Rating?>(null));

            // Act
            var result = await _ratingService.UpdateAsync(999, updateDto);

            // Assert
            Assert.Null(result);
            await _ratingRepositoryMock.DidNotReceive().UpdateAsync(Arg.Any<Rating>());
        }

        [Fact]
        public async Task UpdateAsync_WithOnlyScore_ShouldUpdateOnlyScore()
        {
            // Arrange
            var existingRating = TestDataHelper.CreateTestRating(1, 1, 1, 3, "Original comment");
            var updateDto = new RatingUpdateDTO { Score = 5 };
            _ratingRepositoryMock.GetByIdAsync(1).Returns(existingRating);
            _ratingRepositoryMock.UpdateAsync(Arg.Any<Rating>()).Returns(x => x.Arg<Rating>());

            // Act
            var result = await _ratingService.UpdateAsync(1, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.Score);
            Assert.Equal("Original comment", result.Comment);
            await _ratingRepositoryMock.Received(1).UpdateAsync(Arg.Is<Rating>(r => r.Score == 5 && r.Comment == "Original comment"));
        }

        [Fact]
        public async Task UpdateAsync_WithOnlyComment_ShouldUpdateOnlyComment()
        {
            // Arrange
            var existingRating = TestDataHelper.CreateTestRating(1, 1, 1, 3, "Original comment");
            var updateDto = new RatingUpdateDTO { Comment = "New comment" };
            _ratingRepositoryMock.GetByIdAsync(1).Returns(existingRating);
            _ratingRepositoryMock.UpdateAsync(Arg.Any<Rating>()).Returns(x => x.Arg<Rating>());

            // Act
            var result = await _ratingService.UpdateAsync(1, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Score);
            Assert.Equal("New comment", result.Comment);
            await _ratingRepositoryMock.Received(1).UpdateAsync(Arg.Is<Rating>(r => r.Score == 3 && r.Comment == "New comment"));
        }

        [Fact]
        public async Task UpdateAsync_WithNullValues_ShouldNotUpdateFields()
        {
            // Arrange
            var existingRating = TestDataHelper.CreateTestRating(1, 1, 1, 3, "Original comment");
            var updateDto = new RatingUpdateDTO { Score = null, Comment = null };
            _ratingRepositoryMock.GetByIdAsync(1).Returns(existingRating);
            _ratingRepositoryMock.UpdateAsync(Arg.Any<Rating>()).Returns(x => x.Arg<Rating>());

            // Act
            var result = await _ratingService.UpdateAsync(1, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Score);
            Assert.Equal("Original comment", result.Comment);
            await _ratingRepositoryMock.Received(1).UpdateAsync(Arg.Is<Rating>(r => r.Score == 3 && r.Comment == "Original comment"));
        }

        [Fact]
        public async Task DeleteAsync_WhenRatingExists_ShouldReturnTrue()
        {
            // Arrange
            _ratingRepositoryMock.ExistsAsync(1).Returns(true);

            // Act
            var result = await _ratingService.DeleteAsync(1);

            // Assert
            Assert.True(result);
            await _ratingRepositoryMock.Received(1).DeleteAsync(1);
        }

        [Fact]
        public async Task DeleteAsync_WhenRatingDoesNotExist_ShouldReturnFalse()
        {
            // Arrange
            _ratingRepositoryMock.ExistsAsync(999).Returns(false);

            // Act
            var result = await _ratingService.DeleteAsync(999);

            // Assert
            Assert.False(result);
            await _ratingRepositoryMock.DidNotReceive().DeleteAsync(Arg.Any<int>());
        }
    }
}

