using BL.DTOs.Wishlist;
using BL.DTOs.WishlistItem;
using BL.Services;
using DAL.Models;
using Infrastructure.Repository;
using NSubstitute;

namespace BL.Tests.Services
{
    public class WishlistServiceTests
    {
        private readonly IWishlistRepository _wishlistRepositoryMock;
        private readonly IWishlistItemRepository _wishlistItemRepositoryMock;
        private readonly WishlistService _wishlistService;
        private readonly List<Wishlist> _wishlists;
        private const int TestUserId = 101;

        public WishlistServiceTests()
        {
            _wishlistRepositoryMock = Substitute.For<IWishlistRepository>();
            _wishlistItemRepositoryMock = Substitute.For<IWishlistItemRepository>();
            _wishlistService = new WishlistService(_wishlistRepositoryMock, _wishlistItemRepositoryMock);
            _wishlists = new List<Wishlist>
            {
                new Wishlist { Id = 1, UserId = TestUserId, Name = "My Reading List", Items = new List<WishlistItem>
                    {
                        new WishlistItem { Id = 1, BookId = 1, WishlistId = 1 },
                        new WishlistItem { Id = 2, BookId = 2, WishlistId = 1 }
                    }
                },
                new Wishlist { Id = 2, UserId = TestUserId, Name = "To-Buy List", Items = new List<WishlistItem>() }
            };
        }

        [Fact]
        public async Task GetByIdAsync_WhenWishlistExists_ShouldReturnWishlistDTO()
        {
            // Arrange
            var wishlist = _wishlists.First();
            _wishlistRepositoryMock.GetByIdAsync(wishlist.Id).Returns(wishlist);

            // Act
            var result = await _wishlistService.GetByIdAsync(wishlist.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(wishlist.Id, result.Id);
            Assert.Equal(wishlist.Name, result.Name);
        }

        [Fact]
        public async Task CreateAsync_WithValidData_ShouldCreateAndReturnId()
        {
            // Arrange
            var createDto = new WishlistCreateDTO { Name = "New Wishlist", UserId = TestUserId };
            var newWishlist = new Wishlist { Id = 99, Name = "New Wishlist", UserId = TestUserId };
            _wishlistRepositoryMock.AddAsync(Arg.Any<Wishlist>()).Returns(newWishlist);

            // Act
            var resultId = await _wishlistService.CreateAsync(createDto);

            // Assert
            Assert.Equal(newWishlist.Id, resultId);
            await _wishlistRepositoryMock.Received(1).AddAsync(Arg.Is<Wishlist>(w => w.Name == createDto.Name && w.UserId == TestUserId));
        }

        [Fact]
        public async Task UpdateAsync_WhenWishlistExists_ShouldUpdateName()
        {
            // Arrange
            var wishlist = _wishlists.First();
            var updateDto = new WishlistUpdateDTO { Name = "Updated Wishlist Name" };
            _wishlistRepositoryMock.GetByIdAsync(wishlist.Id).Returns(wishlist);
            _wishlistRepositoryMock.UpdateAsync(Arg.Any<Wishlist>()).Returns(x => x.Arg<Wishlist>());

            // Act
            var result = await _wishlistService.UpdateAsync(wishlist.Id, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(updateDto.Name, result.Name);
            await _wishlistRepositoryMock.Received(1).UpdateAsync(Arg.Is<Wishlist>(w => w.Name == updateDto.Name));
        }

        [Fact]
        public async Task DeleteAsync_WhenWishlistExists_ShouldReturnTrue()
        {
            // Arrange
            var wishlist = _wishlists.First();
            _wishlistRepositoryMock.ExistsAsync(wishlist.Id).Returns(true);

            // Act
            var result = await _wishlistService.DeleteAsync(wishlist.Id);

            // Assert
            Assert.True(result);
            await _wishlistRepositoryMock.Received(1).DeleteAsync(wishlist.Id);
        }

        [Fact]
        public async Task CreateItemAsync_WhenWishlistExists_ShouldCreateItemAndReturnDTO()
        {
            // Arrange
            var wishlist = _wishlists.First();
            var itemDto = new WishlistItemCreateDTO { BookId = 5 };
            var newItem = new WishlistItem { Id = 99, BookId = 5, WishlistId = wishlist.Id };
            _wishlistRepositoryMock.ExistsAsync(wishlist.Id).Returns(true);
            _wishlistItemRepositoryMock.AddAsync(Arg.Any<WishlistItem>()).Returns(newItem);

            // Act
            var result = await _wishlistService.CreateItemAsync(wishlist.Id, itemDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(newItem.Id, result.Id);
            Assert.Equal(itemDto.BookId, result.BookId);
            await _wishlistItemRepositoryMock.Received(1).AddAsync(Arg.Is<WishlistItem>(i => i.WishlistId == wishlist.Id && i.BookId == itemDto.BookId));
        }

        [Fact]
        public async Task CreateItemAsync_WhenWishlistDoesNotExist_ShouldThrowArgumentException()
        {
            // Arrange
            var itemDto = new WishlistItemCreateDTO { BookId = 5 };
            _wishlistRepositoryMock.ExistsAsync(999).Returns(false);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _wishlistService.CreateItemAsync(999, itemDto));
        }

        [Fact]
        public async Task DeleteItemAsync_WhenItemExists_ShouldReturnTrue()
        {
            // Arrange
            var wishlist = _wishlists.First();
            var item = wishlist.Items.First();
            _wishlistItemRepositoryMock.GetByIdAsync(item.Id).Returns(item);

            // Act
            var result = await _wishlistService.DeleteItemAsync(wishlist.Id, item.Id);

            // Assert
            Assert.True(result);
            await _wishlistItemRepositoryMock.Received(1).DeleteAsync(item.Id);
        }

        [Fact]
        public async Task DeleteItemAsync_WhenItemBelongsToDifferentWishlist_ShouldReturnFalse()
        {
            // Arrange
            var wishlist = _wishlists.First();
            var otherWishlist = _wishlists.Last();
            var itemFromOtherWishlist = new WishlistItem { Id = 99, BookId = 9, WishlistId = otherWishlist.Id };
            _wishlistItemRepositoryMock.GetByIdAsync(itemFromOtherWishlist.Id).Returns(itemFromOtherWishlist);

            // Act
            var result = await _wishlistService.DeleteItemAsync(wishlist.Id, itemFromOtherWishlist.Id);

            // Assert
            Assert.False(result);
            await _wishlistItemRepositoryMock.DidNotReceive().DeleteAsync(Arg.Any<int>());
        }
    }
}