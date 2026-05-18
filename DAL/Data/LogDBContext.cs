using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data;

// Separate database context for storing application logs
// This keeps logs separate from the main application data
public class LogDBContext : DbContext
{
    public LogDBContext(DbContextOptions<LogDBContext> options) : base(options)
    {
    }

    public DbSet<RequestLog> RequestLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RequestLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Method).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Path).IsRequired().HasMaxLength(500);
            entity.Property(e => e.UserAgent).HasMaxLength(1000);
            entity.Property(e => e.QueryString).HasMaxLength(2000);
            entity.Property(e => e.ContentType).HasMaxLength(100);
            entity.Property(e => e.ResponseContentType).HasMaxLength(100);
            
            // Create indexes for commonly queried fields for better performance
            entity.HasIndex(e => e.Created);
            entity.HasIndex(e => e.Method);
            entity.HasIndex(e => e.StatusCode);
            entity.HasIndex(e => e.RemoteIpAddress);
        });

        base.OnModelCreating(modelBuilder);
    }
}
