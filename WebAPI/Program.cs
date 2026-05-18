using BL.Middlewares;
using BL.Mappings;
using BL.Services;
using BL.Services.Interfaces;
using DAL.Data;
using DAL.Models;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Diagnostics;
using WebAPI.Middlewares;

namespace WebAPI;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddMemoryCache();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "BookHub", Version = "v1" });

            // Configure Swagger to accept a static token
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "Enter the API key as follows: Bearer TodoHardcodedToken123",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] { }
                }
            });
        });

        var envName = builder.Environment.EnvironmentName;

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{envName}.json", optional: true, reloadOnChange: true)
            .Build();

        var sqliteConnectionString = configuration.GetConnectionString("DefaultConnection");
        var logConnectionString = configuration.GetConnectionString("LogConnection");

        builder.Services.AddDbContextFactory<DBContext>(options =>
        {
            options
                .UseSqlite(
                    sqliteConnectionString,
                    x => x.MigrationsAssembly("DAL.API.Migrations")
                )
                .EnableSensitiveDataLogging();

            options
                .LogTo(s => Debug.WriteLine(s))
                .UseLazyLoadingProxies();
            
        });

        builder.Services.AddDbContextFactory<LogDBContext>(options =>
        {
            options.UseSqlite(logConnectionString);
        });
        builder.Services.AddIdentity<LocalIdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<DBContext>()
            .AddDefaultTokenProviders();

        var webRootPath = builder.Environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        var uploadsRoot = Path.Combine(webRootPath, "uploads");
        builder.Services.AddScoped<IFileService>(_ => new FileService(uploadsRoot));
        builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
        builder.Services.AddScoped<IBookRepository, BookRepository>();
        builder.Services.AddScoped<IAuditBookRepository, AuditBookRepository>();
        builder.Services.AddScoped<IGenreRepository, GenreRepository>();
        builder.Services.AddScoped<IOrderRepository, OrderRepository>();
        builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();
        builder.Services.AddScoped<IRatingRepository, RatingRepository>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
        builder.Services.AddScoped<IWishlistItemRepository, WishlistItemRepository>();
        builder.Services.AddScoped<IGiftCardRepository, GiftCardRepository>();
        builder.Services.AddScoped<IGiftCardCouponRepository, GiftCardCouponRepository>();

        builder.Services.AddLogging();
        builder.Services.AddScoped<IBookService, BookService>();
        builder.Services.AddScoped<IGenreService, GenreService>();
        builder.Services.AddScoped<IAuthorService, AuthorService>();
        builder.Services.AddScoped<IPublisherService, PublisherService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IWishlistService, WishlistService>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<IRatingService, RatingService>();
        builder.Services.AddScoped<ILogService, LogService>();
        builder.Services.AddScoped<ISearchService, SearchService>();
        builder.Services.AddScoped<IGiftCardService, GiftCardService>();
        builder.Services.AddHttpContextAccessor();

        OrderMappingConfig.RegisterMappings();
        BookMappingConfig.RegisterMappings();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DBContext>();
            db.Database.Migrate();

            var logDb = scope.ServiceProvider.GetRequiredService<LogDBContext>();
            logDb.Database.EnsureCreated();
        }


        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<RequestLoggingMiddleware>("API");

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.UseMiddleware<TokenAuthenticationMiddleware>();

        app.UseMiddleware<ResponseFormatMiddleware>();

        app.MapControllers();

        app.Run();
    }
}