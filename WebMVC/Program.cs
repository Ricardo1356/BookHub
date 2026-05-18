using BL.Middlewares;
using BL.Mappings;
using BL.Services;
using BL.Services.Interfaces;
using DAL.Data;
using DAL.Models;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebMVC.Helper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var sqliteConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var logConnectionString = builder.Configuration.GetConnectionString("LogConnection");

builder.Services.AddDbContextFactory<DBContext>(options => 
    options.UseSqlite(sqliteConnectionString, x => x.MigrationsAssembly("DAL.MVC.Migrations"))
        .LogTo(s => Debug.WriteLine(s))
        .UseLazyLoadingProxies()
);

builder.Services.AddDbContextFactory<LogDBContext>(options =>
{
    options.UseSqlite(logConnectionString);
});

builder.Services.AddIdentity<LocalIdentityUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
    }
    )
    .AddEntityFrameworkStores<DBContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
});

builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var uploadsRoot = Path.Combine(
    builder.Environment.WebRootPath,
    "uploads"
);
builder.Services.AddScoped<IFileService>(_ => new FileService(uploadsRoot));
builder.Services.ConfigureApplicationCookie(options => { options.LoginPath = "/Account/Login"; });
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
builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.Filters.Add(new AuthorizeFilter(policy));
});

OrderMappingConfig.RegisterMappings();
BookMappingConfig.RegisterMappings();

var envName = builder.Environment.EnvironmentName;
Console.WriteLine($"Env Name: {envName}");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var services = scope.ServiceProvider;

        var userManager = services.GetRequiredService<UserManager<LocalIdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var dbContextFactory = services.GetRequiredService<IDbContextFactory<DBContext>>();
        var db = scope.ServiceProvider.GetRequiredService<DBContext>();
        db.Database.Migrate();

        var logDb = scope.ServiceProvider.GetRequiredService<LogDBContext>();
        logDb.Database.EnsureCreated();

        await IdentitySeeder.SeedAdminAsync(userManager, roleManager, db);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error during seeding:");
        Console.WriteLine(ex);
    }
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseMiddleware<RequestLoggingMiddleware>("MVC");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapControllerRoute(
    "default",
    "{controller=Home}/{action=Index}/{id?}");

app.Run();