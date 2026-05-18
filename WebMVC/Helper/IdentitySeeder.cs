using DAL.Data;
using DAL.Models;
using DAL.MVC.Migrations.Migrations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace WebMVC.Helper
{
    public class IdentitySeeder
    {
        public static async Task SeedAdminAsync(UserManager<LocalIdentityUser> userManager, RoleManager<IdentityRole> roleManager, DBContext dbContext)
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var adminUser = await userManager.FindByEmailAsync("admin@example.com");
            var existingUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == "admin@example.com");
            if (existingUser == null)
            {
                existingUser = new User
                {
                    Username = "admin",
                    Email = "admin@example.com",
                    Role = DAL.Enums.UserRole.Admin,
                };
                await dbContext.Users.AddAsync(existingUser);
                await dbContext.SaveChangesAsync();
            }
            if (adminUser == null)
            {
                adminUser = new LocalIdentityUser
                {
                    UserName = "admin",
                    Email = "admin@example.com",
                    EmailConfirmed = true,
                    UserId = existingUser.Id,
                };

                var result = await userManager.CreateAsync(adminUser, "Admin1234!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}
