using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;
using Store.Models.ViewModels;

namespace Store.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;
    public AccountController(ApplicationDbContext db) { _db = db; }

    [HttpGet("/register")]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost("/register")]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        if (await _db.Users.AnyAsync(u => u.Username == vm.Username))
        {
            ModelState.AddModelError("", "Username already exists.");
            return View(vm);
        }

        var user = new User
        {
            Username = vm.Username,
            FullName = vm.FullName,
            Password = vm.Password
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Registration successful. You can now log in.";
        return RedirectToAction("Login");
    }

    [HttpGet("/login")]
    public IActionResult Login() => View(new LoginViewModel());

    [HttpPost("/login")]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == vm.Username && u.Password == vm.Password);
        if (user == null)
        {
            TempData["Error"] = "Username or password is incorrect.";
            return View(vm);
        }


        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("FullName", user.FullName)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        TempData["Success"] = "Logged in successfully.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet("/profile")]
    public async Task<IActionResult> Profile()
    {
        var username = User.Identity!.Name!;
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        return View(user);
    }

    [Authorize]
    [HttpPost("/logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        TempData["Success"] = "Logged out successfully.";
        return RedirectToAction("Index", "Home");
    }
}
