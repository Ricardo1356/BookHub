using DAL.Enums;
using DAL.Models;
using System.Collections.Generic;

namespace TestUtilities.Data
{
    public static class TestDataLists
    {
        public static List<Author> GetAuthors() =>
            new()
            {
                TestDataHelper.CreateTestAuthor(1, "George", "Orwell"),
                TestDataHelper.CreateTestAuthor(2, "J.R.R.", "Tolkien"),
                TestDataHelper.CreateTestAuthor(3, "Jane", "Austen"),
                TestDataHelper.CreateTestAuthor(4, "Agatha", "Christie")
            };

        public static List<Genre> GetGenres() =>
            new()
            {
                TestDataHelper.CreateTestGenre(1, "Dystopian"),
                TestDataHelper.CreateTestGenre(2, "Fantasy"),
                TestDataHelper.CreateTestGenre(3, "Romance"),
                TestDataHelper.CreateTestGenre(4, "Mystery")
            };

        public static List<Publisher> GetPublishers() =>
            new()
            {
                TestDataHelper.CreateTestPublisher(1, "Secker & Warburg"),
                TestDataHelper.CreateTestPublisher(2, "Allen & Unwin"),
                TestDataHelper.CreateTestPublisher(3, "T. Egerton"),
                TestDataHelper.CreateTestPublisher(4, "The Bodley Head")
            };

        public static List<Book> GetBooks() =>
            new()
            {
                TestDataHelper.CreateTestBook([1, 3, 4], 1, "1984", authorId: 1, publisherId: 1, price: 15.00m),
                TestDataHelper.CreateTestBook([1, 2], 2, "The Hobbit", authorId: 2, publisherId: 2, price: 25.50m),
                TestDataHelper.CreateTestBook([3, 4], 3, "Pride and Prejudice", authorId: 3, publisherId: 3, price: 12.99m),
                TestDataHelper.CreateTestBook([1, 2], 4, "The Mysterious Affair at Styles", authorId: 4,publisherId: 4, price: 18.25m)
            };

        public static List<User> GetUsers() =>
            new()
            {
                TestDataHelper.CreateTestUser(1, "aaa@gmail.com", "test"),
                TestDataHelper.CreateTestUser(2, "bbb@gmail.com", "test2"),
                TestDataHelper.CreateTestUser(3, "ccc@gmail.com", "test3"),
                TestDataHelper.CreateTestUser(4, "ddd@gmail.com", "test4")
            };

        public static List<Order> GetOrders(int userId) =>
            new()
            {
                new Order
                {
                    Id = 1,
                    UserId = userId,
                    OrderDate = new System.DateTime(2023, 1, 15),
                    Status = OrderStatus.Completed,
                    Items = new List<OrderItem>
                    {
                        new() { Id = 1, BookId = 1, Quantity = 1, UnitPrice = 15.00m, OrderId = 1 },
                        new() { Id = 2, BookId = 2, Quantity = 1, UnitPrice = 25.50m, OrderId = 1 }
                    }
                },
                new Order
                {
                    Id = 2,
                    UserId = userId,
                    OrderDate = new System.DateTime(2023, 5, 20),
                    Status = OrderStatus.Shipped,
                    Items = new List<OrderItem>
                    {
                        new() { Id = 3, BookId = 3, Quantity = 2, UnitPrice = 12.99m, OrderId = 2 }
                    }
                }
            };
    }
}
