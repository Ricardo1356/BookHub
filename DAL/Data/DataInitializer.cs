using Bogus;
using DAL.Enums;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace DAL.Data;

public static class DataInitializer
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        var users = GenerateUsers(10);
        var genres = GenerateGenres(5);
        var authors = GenerateAuthors(10);
        var publishers = GeneratePublishers(5);
        var bookGenres = new List<BookGenre>();
        var books = GenerateBooks(30, authors, genres, publishers, users, out bookGenres);
        var auditBooks = GenerateAuditBooks(books, users);
        var orders = GenerateOrders(10, users);
        var orderItems = GenerateOrderItems(orders, books);
        var ratings = GenerateRatings(users, books);
        var wishlists = GenerateWishlists(users);
        var wishlistItems = GenerateWishlistItems(wishlists, books);
        var giftCardCoupons = new List<GiftCardCoupon>();
        var giftCards = GenerateGiftCards(5, out giftCardCoupons);

        modelBuilder.Entity<User>().HasData(users);
        modelBuilder.Entity<Genre>().HasData(genres);
        modelBuilder.Entity<Author>().HasData(authors);
        modelBuilder.Entity<Publisher>().HasData(publishers);
        modelBuilder.Entity<Book>().HasData(books);
        modelBuilder.Entity<AuditBook>().HasData(auditBooks);
        modelBuilder.Entity<Order>().HasData(orders);
        modelBuilder.Entity<OrderItem>().HasData(orderItems);
        modelBuilder.Entity<Rating>().HasData(ratings);
        modelBuilder.Entity<Wishlist>().HasData(wishlists);
        modelBuilder.Entity<WishlistItem>().HasData(wishlistItems);
        modelBuilder.Entity<BookGenre>().HasData(bookGenres);
        modelBuilder.Entity<GiftCard>().HasData(giftCards);
        modelBuilder.Entity<GiftCardCoupon>().HasData(giftCardCoupons);
    }

    private static List<User> GenerateUsers(int count)
    {
        int id = 1;
        var faker = new Faker<User>()
            .RuleFor(u => u.Id, _ => id++)
            .RuleFor(u => u.Email, f => f.Internet.Email())
            .RuleFor(u => u.Role, f => f.PickRandom<UserRole>())
            .RuleFor(u => u.Username, f => f.Internet.UserName());
        return faker.Generate(count);
    }

    private static List<Genre> GenerateGenres(int count)
    {
        int id = 1;
        var faker = new Faker<Genre>()
            .RuleFor(g => g.Id, _ => id++)
            .RuleFor(g => g.Name, f => f.Music.Genre());

        return faker.Generate(count);
    }

    private static List<Author> GenerateAuthors(int count)
    {
        int id = 1;
        var faker = new Faker<Author>()
            .RuleFor(a => a.Id, _ => id++)
            .RuleFor(a => a.FirstName, f => f.Name.FirstName())
            .RuleFor(a => a.LastName, f => f.Name.LastName());

        return faker.Generate(count);
    }

    private static List<Publisher> GeneratePublishers(int count)
    {
        int id = 1;
        var faker = new Faker<Publisher>()
            .RuleFor(p => p.Id, _ => id++)
            .RuleFor(p => p.Name, f => f.Company.CompanyName());

        return faker.Generate(count);
    }

    private static List<Book> GenerateBooks(int count, List<Author> authors, List<Genre> genres, List<Publisher> publishers, List<User> users, out List<BookGenre> bookGenres)
    {
        int id = 1;
        var faker = new Faker<Book>()
            .UseSeed(12345)
            .RuleFor(b => b.Id, _ => id++)
            .RuleFor(b => b.Title, f => f.Lorem.Sentence(3))
            .RuleFor(b => b.AuthorId, (f, b) => authors[(b.Id - 1) % authors.Count].Id)
            .RuleFor(b => b.PublishedYear, f => f.Date.Past(50).Year)
            .RuleFor(b => b.Description, f => f.Lorem.Paragraph())
            .RuleFor(b => b.ISBN, f => f.Commerce.Ean13())
            .RuleFor(b => b.CoverImageUrl, f => f.Image.PicsumUrl())
            .RuleFor(b => b.Price, f => f.Random.Decimal(5, 50))
            .RuleFor(b => b.PublisherId, (f,b) => publishers[(b.Id - 1) % publishers.Count].Id);
        var books = faker.Generate(count);

        var allPairs = books
        .SelectMany(b => genres, (b, g) => new { BookId = b.Id, GenreId = g.Id })
        .OrderBy(_ => Guid.NewGuid())
        .ToList();

        var bookGenreId = 1;
        var rng = new Random(0);
        bookGenres = new List<BookGenre>();
        var bookGroups = allPairs.GroupBy(p => p.BookId);

        foreach (var group in bookGroups)
        {
            var ordered = group.OrderBy(p => p.GenreId).ToList();
            var amount = rng.Next(1, 4);
            var selected = ordered.Take(amount);
            var primary = selected.First();

            foreach (var p in selected)
            {
                bookGenres.Add(new BookGenre
                {
                    Id = bookGenreId++,
                    BookId = p.BookId,
                    GenreId = p.GenreId,
                    IsPrimary = (p == primary)
                });
            }
        }
        return books;
    }

    private static List<Order> GenerateOrders(int count, List<User> users)
    {
        int id = 1;
        var faker = new Faker<Order>()
            .UseSeed(12345)
            .RuleFor(o => o.Id, _ => id++)
            .RuleFor(o => o.UserId, f => f.PickRandom(users).Id)
            .RuleFor(o => o.OrderDate, _ => new DateTime(2025, 01, 15))
            .RuleFor(o => o.TotalAmount, f => f.Random.Decimal(10, 200))
            .RuleFor(o => o.Status, f => f.PickRandom<OrderStatus>());

        return faker.Generate(count);
    }

    private static List<OrderItem> GenerateOrderItems(List<Order> orders, List<Book> books)
    {
        int id = 1;
        var faker = new Faker<OrderItem>()
            .UseSeed(12345)
            .RuleFor(oi => oi.Id, _ => id++)
            .RuleFor(oi => oi.OrderId, f => f.PickRandom(orders).Id)
            .RuleFor(oi => oi.BookId, f => f.PickRandom(books).Id)
            .RuleFor(oi => oi.Quantity, f => f.Random.Int(1, 3))
            .RuleFor(oi => oi.UnitPrice, f => f.Random.Decimal(5, 30));

        return faker.Generate(orders.Count * 2);
    }

    private static List<Rating> GenerateRatings(List<User> users, List<Book> books)
    {
        int id = 1;
        var faker = new Faker<Rating>()
            .UseSeed(12345)
            .RuleFor(r => r.Id, _ => id++)
            .RuleFor(r => r.UserId, f => f.PickRandom(users).Id)
            .RuleFor(r => r.BookId, f => f.PickRandom(books).Id)
            .RuleFor(r => r.Score, f => f.Random.Int(1, 5))
            .RuleFor(r => r.Comment, f => f.Lorem.Sentence(6));

        return faker.Generate(20);
    }

    private static List<Wishlist> GenerateWishlists(List<User> users)
    {
        int id = 1;
        var faker = new Faker<Wishlist>()
            .UseSeed(12345)
            .RuleFor(w => w.Id, _ => id++)
            .RuleFor(w => w.UserId, f => f.PickRandom(users).Id)
            .RuleFor(w => w.Name, f => f.Lorem.Word() + " Collection");

        return faker.Generate(users.Count);
    }

    private static List<WishlistItem> GenerateWishlistItems(List<Wishlist> wishlists, List<Book> books)
    {
        var allPairs = wishlists
        .SelectMany(w => books, (w, b) => new { WishlistId = w.Id, BookId = b.Id })
        .OrderBy(_ => Guid.NewGuid())
        .ToList();

        int id = 1;
        var wishlistItems = allPairs
            .Take(wishlists.Count * 3)
            .Select(p => new WishlistItem
            {
                Id = id++,
                WishlistId = p.WishlistId,
                BookId = p.BookId
            })
            .ToList();

        return wishlistItems;
    }

    private static List<GiftCard> GenerateGiftCards(int count, out List<GiftCardCoupon> giftCardCoupons)
    {
        int id = 1;
        var now = DateTime.UtcNow;
        
        var faker = new Faker<GiftCard>()
            .UseSeed(12345)
            .RuleFor(g => g.Id, _ => id++)
            .RuleFor(g => g.Name, f => f.Commerce.ProductAdjective() + " " + f.Commerce.ProductName() + " Gift Card")
            .RuleFor(g => g.Amount, f => f.PickRandom(new[] { 10m, 25m, 50m, 100m, 200m }))
            .RuleFor(g => g.ValidFrom, f => now.AddDays(f.Random.Int(-30, 0)))
            .RuleFor(g => g.ValidTo, f => now.AddDays(f.Random.Int(30, 180)));

        var giftCards = faker.Generate(count);

        // Generate coupons for each gift card
        giftCardCoupons = new List<GiftCardCoupon>();
        int couponId = 1;
        var couponFaker = new Faker();

        foreach (var giftCard in giftCards)
        {
            int couponsCount = couponFaker.Random.Int(2, 5);
            for (int i = 0; i < couponsCount; i++)
            {
                giftCardCoupons.Add(new GiftCardCoupon
                {
                    Id = couponId++,
                    GiftCardId = giftCard.Id,
                    Code = $"{giftCard.Name.Replace(" ", "").ToUpper().Substring(0, Math.Min(6, giftCard.Name.Replace(" ", "").Length))}{giftCard.Id:D2}-{i + 1:D3}",
                    IsUsed = false,
                    OrderId = null
                });
            }
        }

        return giftCards;
    }
    
    private static List<AuditBook> GenerateAuditBooks(List<Book> books, List<User> users)
    {
        int id = 1;
        return books.Select(book => new AuditBook
        {
            Id = id++,
            BookId = book.Id,
            EditorId = users[(book.Id - 1) % users.Count].Id,
            EditCount = 0
        }).ToList();
    }
}