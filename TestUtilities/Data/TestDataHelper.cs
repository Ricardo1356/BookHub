using DAL.Enums;
using DAL.Models;

namespace TestUtilities.Data
{
    public static class TestDataHelper
    {
        public static Book CreateTestBook(
            List<int> genres,
            int id = 1,
            string title = "Test Book",
            string isbn = "123-4567890123",
            int authorId = 1,
            int publisherId = 1,
            decimal price = 9.99m,
            string description = "Test Description"
        )
        {
            var random = new Random();
            var primaryGenreId = genres[random.Next(genres.Count)];

            return new Book
            {
                Id = id,
                Title = title,
                ISBN = isbn,
                AuthorId = authorId,
                PublisherId = publisherId,
                Price = price,
                Genres = genres.Select(gid => new BookGenre { GenreId = gid, BookId = id, IsPrimary = primaryGenreId == gid }).ToList(),
                Description = description
            };
        }

        public static Author CreateTestAuthor(int id, string firstName, string lastName)
        {
            return new Author { Id = id, FirstName = firstName, LastName = lastName };
        }

        public static Genre CreateTestGenre(int id, string name)
        {
            return new Genre { Id = id, Name = name };
        }

        public static User CreateTestUser(int id, string email, string username)
        {
            return new User { Id = id, Username = username, Email = email };
        }

        public static Publisher CreateTestPublisher(int id, string name)
        {
            return new Publisher { Id = id, Name = name };
        }

        public static Order CreateTestOrder(int id, int userId)
        {
            return new Order
            {
                Id = id,
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                Items = new List<OrderItem>()
            };
        }

        public static OrderItem CreateTestOrderItem(int id, int bookId, int quantity, decimal unitPrice)
        {
            return new OrderItem
            {
                Id = id,
                BookId = bookId,
                Quantity = quantity,
                UnitPrice = unitPrice
            };
        }

        public static Wishlist CreateTestWishlist(int id, int userId, string name)
        {
            return new Wishlist { Id = id, UserId = userId, Name = name, Items = new List<WishlistItem>() };
        }

        public static WishlistItem CreateTestWishlistItem(int bookId, int wishlistId)
        {
            return new WishlistItem { BookId = bookId, WishlistId = wishlistId };
        }

        public static Rating CreateTestRating(int id, int userId, int bookId, int score = 5, string? comment = null)
        {
            return new Rating { Id = id, UserId = userId, BookId = bookId, Score = score, Comment = comment };
        }

        public static GiftCard CreateTestGiftCard(int id, string name, decimal amount, DateTime validFrom, DateTime validTo)
        {
            return new GiftCard
            {
                Id = id,
                Name = name,
                Amount = amount,
                ValidFrom = validFrom,
                ValidTo = validTo,
                Coupons = new List<GiftCardCoupon>()
            };
        }

        public static GiftCardCoupon CreateTestGiftCardCoupon(int id, int giftCardId, string code, bool isUsed = false, int? orderId = null)
        {
            return new GiftCardCoupon
            {
                Id = id,
                GiftCardId = giftCardId,
                Code = code,
                IsUsed = isUsed,
                OrderId = orderId
            };
        }
    }
}
