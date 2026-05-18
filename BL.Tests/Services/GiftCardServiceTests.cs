using BL.DTOs.GiftCard;
using BL.DTOs.GiftCardCoupon;
using BL.Services;
using DAL.Models;
using Infrastructure.Repository;
using NSubstitute;
using TestUtilities.Data;

namespace BL.Tests.Services
{
    public class GiftCardServiceTests
    {
        private readonly IGiftCardRepository _giftCardRepositoryMock;
        private readonly IGiftCardCouponRepository _giftCardCouponRepositoryMock;
        private readonly GiftCardService _giftCardService;
        private readonly List<GiftCard> _giftCards;

        public GiftCardServiceTests()
        {
            _giftCardRepositoryMock = Substitute.For<IGiftCardRepository>();
            _giftCardCouponRepositoryMock = Substitute.For<IGiftCardCouponRepository>();
            _giftCardService = new GiftCardService(_giftCardRepositoryMock, _giftCardCouponRepositoryMock);

            _giftCards = new List<GiftCard>
  {
     TestDataHelper.CreateTestGiftCard(1, "Holiday Special", 100m, DateTime.UtcNow.AddDays(-10), DateTime.UtcNow.AddDays(20)),
   TestDataHelper.CreateTestGiftCard(2, "Summer Sale", 50m, DateTime.UtcNow.AddDays(-5), DateTime.UtcNow.AddDays(30)),
      TestDataHelper.CreateTestGiftCard(3, "Winter Promo", 200m, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(40))
            };
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllGiftCards()
        {
            // Arrange
            _giftCardRepositoryMock.GetAllAsync().Returns(_giftCards);

            // Act
            var result = await _giftCardService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(_giftCards.Count, result.Count);
        }

        [Fact]
        public async Task GetAllAsync_WithFilterAndPagination_ShouldReturnPagedResult()
        {
            // Arrange
            var filter = new GiftCardFilterDTO { Name = "Holiday" };
            var filteredCards = _giftCards.Where(g => g.Name.Contains("Holiday")).ToList();
            var pagedTuple = (Items: (IEnumerable<GiftCard>)filteredCards, TotalCount: filteredCards.Count);

            _giftCardRepositoryMock.GetFilteredAsync(
            filter.Name,
               filter.ValidFrom,
           filter.ValidTo,
             1,
               20)
           .Returns(pagedTuple);

            // Act
            var result = await _giftCardService.GetFilteredAsync(filter, 1, 20);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.TotalCount);
            Assert.Single(result.Items);
            Assert.Equal("Holiday Special", result.Items.First().Name);
        }

        [Fact]
        public async Task GetByIdAsync_WhenGiftCardExists_ShouldReturnGiftCardDTO()
        {
            // Arrange
            var giftCard = _giftCards.First();
            _giftCardRepositoryMock.GetByIdAsync(giftCard.Id).Returns(giftCard);

            // Act
            var result = await _giftCardService.GetByIdAsync(giftCard.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(giftCard.Id, result.Id);
            Assert.Equal(giftCard.Name, result.Name);
            Assert.Equal(giftCard.Amount, result.Amount);
        }

        [Fact]
        public async Task GetByIdAsync_WhenGiftCardDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _giftCardRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<GiftCard?>(null));

            // Act
            var result = await _giftCardService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetGiftCardByIdWithCouponsAsync_WhenExists_ShouldReturnWithCoupons()
        {
            // Arrange
            var giftCard = _giftCards.First();
            giftCard.Coupons = new List<GiftCardCoupon>
    {
           TestDataHelper.CreateTestGiftCardCoupon(1, giftCard.Id, "HOLIDAY2024-001"),
        TestDataHelper.CreateTestGiftCardCoupon(2, giftCard.Id, "HOLIDAY2024-002")
       };
            _giftCardRepositoryMock.GetByIdWithCouponsAsync(giftCard.Id).Returns(giftCard);

            // Act
            var result = await _giftCardService.GetGiftCardByIdWithCouponsAsync(giftCard.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(giftCard.Id, result.Id);
            Assert.Equal(2, result.Coupons.Count);
        }

        [Fact]
        public async Task CreateAsync_WithUniqueName_ShouldCreateGiftCardAndCoupons()
        {
            // Arrange
            var createDto = new GiftCardCreateDTO
            {
                Name = "New Gift Card",
                Amount = 150m,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddDays(30),
                Coupons = new List<GiftCardCouponCreateDTO>
                {
      new GiftCardCouponCreateDTO { Code = "NEW001" },
            new GiftCardCouponCreateDTO { Code = "NEW002" },
      new GiftCardCouponCreateDTO { Code = "NEW003" }
             }
            };

            var newGiftCard = new GiftCard
            {
                Id = 10,
                Name = createDto.Name,
                Amount = createDto.Amount,
                ValidFrom = createDto.ValidFrom,
                ValidTo = createDto.ValidTo
            };

            _giftCardRepositoryMock.ExistsAsync(createDto.Name).Returns(false);
            _giftCardRepositoryMock.AddAsync(Arg.Any<GiftCard>()).Returns(newGiftCard);

            // Act
            var resultId = await _giftCardService.CreateAsync(createDto);

            // Assert
            Assert.Equal(newGiftCard.Id, resultId);
            await _giftCardRepositoryMock.Received(1).AddAsync(Arg.Is<GiftCard>(g => g.Name == createDto.Name));
            await _giftCardCouponRepositoryMock.Received(3).AddAsync(Arg.Any<GiftCardCoupon>());
        }

        [Fact]
        public async Task CreateAsync_WithDuplicateName_ShouldThrowArgumentException()
        {
            // Arrange
            var createDto = new GiftCardCreateDTO
            {
                Name = "Holiday Special",
                Amount = 100m,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddDays(30),
                Coupons = new List<GiftCardCouponCreateDTO>()
            };

            _giftCardRepositoryMock.ExistsAsync(createDto.Name).Returns(true);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _giftCardService.CreateAsync(createDto));
            await _giftCardRepositoryMock.DidNotReceive().AddAsync(Arg.Any<GiftCard>());
        }

        [Fact]
        public async Task UpdateAsync_WhenGiftCardExists_ShouldUpdateAndReturn()
        {
            // Arrange
            var giftCard = _giftCards.First();
            var updateDto = new GiftCardUpdateDTO
            {
                Name = "Updated Name",
                Amount = 120m,
                ValidFrom = giftCard.ValidFrom,
                ValidTo = giftCard.ValidTo.AddDays(10)
            };

            _giftCardRepositoryMock.ExistsAsync(giftCard.Id, updateDto.Name).Returns(false);
            _giftCardRepositoryMock.GetByIdAsync(giftCard.Id).Returns(giftCard);
            _giftCardRepositoryMock.UpdateAsync(Arg.Any<GiftCard>()).Returns(x => x.Arg<GiftCard>());

            // Act
            var result = await _giftCardService.UpdateAsync(giftCard.Id, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(updateDto.Name, result.Name);
            Assert.Equal(updateDto.Amount, result.Amount);
            await _giftCardRepositoryMock.Received(1).UpdateAsync(Arg.Is<GiftCard>(g => g.Name == updateDto.Name));
        }

        [Fact]
        public async Task UpdateAsync_WhenGiftCardDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            var updateDto = new GiftCardUpdateDTO
            {
                Name = "Updated Name",
                Amount = 120m,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddDays(30)
            };

            _giftCardRepositoryMock.GetByIdAsync(999).Returns(Task.FromResult<GiftCard?>(null));

            // Act
            var result = await _giftCardService.UpdateAsync(999, updateDto);

            // Assert
            Assert.Null(result);
            await _giftCardRepositoryMock.DidNotReceive().UpdateAsync(Arg.Any<GiftCard>());
        }

        [Fact]
        public async Task UpdateAsync_WithDuplicateName_ShouldThrowArgumentException()
        {
            // Arrange
            var giftCard = _giftCards.First();
            var updateDto = new GiftCardUpdateDTO
            {
                Name = "Summer Sale", // Name of another gift card
                Amount = 120m,
                ValidFrom = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddDays(30)
            };

            _giftCardRepositoryMock.ExistsAsync(giftCard.Id, updateDto.Name).Returns(true);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _giftCardService.UpdateAsync(giftCard.Id, updateDto));
            await _giftCardRepositoryMock.DidNotReceive().UpdateAsync(Arg.Any<GiftCard>());
        }

        [Fact]
        public async Task DeleteAsync_WhenGiftCardExists_ShouldReturnTrue()
        {
            // Arrange
            var giftCard = _giftCards.First();
            _giftCardRepositoryMock.ExistsAsync(giftCard.Id).Returns(true);

            // Act
            var result = await _giftCardService.DeleteAsync(giftCard.Id);

            // Assert
            Assert.True(result);
            await _giftCardRepositoryMock.Received(1).DeleteAsync(giftCard.Id);
        }

        [Fact]
        public async Task DeleteAsync_WhenGiftCardDoesNotExist_ShouldReturnFalse()
        {
            // Arrange
            _giftCardRepositoryMock.ExistsAsync(999).Returns(false);

            // Act
            var result = await _giftCardService.DeleteAsync(999);

            // Assert
            Assert.False(result);
            await _giftCardRepositoryMock.DidNotReceive().DeleteAsync(Arg.Any<int>());
        }
    }
}
