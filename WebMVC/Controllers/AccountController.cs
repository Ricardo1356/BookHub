using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMVC.Controllers;
using WebMVC.Models.Account;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly SignInManager<LocalIdentityUser> _signInManager;
    private readonly UserManager<LocalIdentityUser> _userManager;

    public AccountController(UserManager<LocalIdentityUser> userManager, SignInManager<LocalIdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new LocalIdentityUser
            { UserName = model.Username, Email = model.Email, User = new User { Username = model.Username, Email = model.Email }, };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, false);
                return RedirectToAction(nameof(Login), nameof(AccountController).Replace("Controller", ""));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        return View(model);
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Books");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        }

        return View(model);
    }

    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(HomeController.Index), nameof(HomeController).Replace("Controller", ""));
    }

    public IActionResult LoginSuccess()
    {
        return View();
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Users()
    {
        var userService = HttpContext.RequestServices.GetRequiredService<BL.Services.Interfaces.IUserService>();
        var users = await userService.GetAllAsync();
        return View(users);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ResetPassword(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var model = new ResetPasswordViewModel
        {
            UserId = user.Id,
            UserName = user.UserName ?? "",
            Email = user.Email ?? ""
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null)
        {
            return NotFound();
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

        if (result.Succeeded)
        {
            return RedirectToAction(nameof(Users));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id)
    {
        var userService = HttpContext.RequestServices.GetRequiredService<BL.Services.Interfaces.IUserService>();
        var user = await userService.GetByIdAsync(id);
        
        if (user == null)
        {
            return NotFound();
        }

        var dbContextFactory = HttpContext.RequestServices.GetRequiredService<IDbContextFactory<DAL.Data.DBContext>>();
        using var dbContext = await dbContextFactory.CreateDbContextAsync();
        var userEntity = await dbContext.Users.FindAsync(id);
        
        var updateDto = new BL.DTOs.User.UserUpdateDTO
        {
            Username = userEntity?.Username,
            Email = user.Email
        };
        
        ViewBag.UserId = id;
        ViewBag.User = user;
        return View(updateDto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, BL.DTOs.User.UserUpdateDTO dto)
    {
        if (!ModelState.IsValid)
        {
            var userService = HttpContext.RequestServices.GetRequiredService<BL.Services.Interfaces.IUserService>();
            var user = await userService.GetByIdAsync(id);
            ViewBag.UserId = id;
            ViewBag.User = user;
            return View(dto);
        }

        var userServiceForUpdate = HttpContext.RequestServices.GetRequiredService<BL.Services.Interfaces.IUserService>();
        var updated = await userServiceForUpdate.UpdateAsync(id, dto);
        
        if (updated == null)
        {
            return NotFound();
        }

        var identityUser = _userManager.Users.FirstOrDefault(u => u.UserId == id);
        if (identityUser != null)
        {
            if (dto.Email != null)
            {
                identityUser.Email = dto.Email;
                identityUser.UserName = dto.Username ?? dto.Email;
            }
            else if (dto.Username != null)
            {
                identityUser.UserName = dto.Username;
            }
            
            await _userManager.UpdateAsync(identityUser);
        }

        TempData["SuccessMessage"] = "User updated successfully.";
        return RedirectToAction(nameof(Users));
    }
}