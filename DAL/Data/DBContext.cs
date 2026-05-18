using DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data;

public class DBContext : IdentityDbContext<LocalIdentityUser>
{
    public DBContext(DbContextOptions<DBContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Publisher> Publishers { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<AuditBook> AuditBooks { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<WishlistItem> WishlistItems { get; set; }
    public DbSet<GiftCard> GiftCards { get; set; }
    public DbSet<GiftCardCoupon> GiftCardCoupons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            relationship.DeleteBehavior = DeleteBehavior.Cascade;
        
        modelBuilder.Entity<AuditBook>()
            .HasOne(a => a.Book)
            .WithOne(b => b.Audit)
            .HasForeignKey<AuditBook>(a => a.BookId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Seed();

        base.OnModelCreating(modelBuilder);
    }

    public override int SaveChanges()
    {
        var auditBooks = ChangeTracker.Entries<AuditBook>()
            .Where(e => e.State == EntityState.Modified)
            .Select(e => e.Entity);

        foreach (var auditBook in auditBooks)
        {
            auditBook.UpdatedAt = DateTime.Now;
        }

        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var auditBooks = ChangeTracker.Entries<AuditBook>()
            .Where(e => e.State == EntityState.Modified)
            .Select(e => e.Entity);

        foreach (var auditBook in auditBooks)
        {
            auditBook.UpdatedAt = DateTime.Now;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}