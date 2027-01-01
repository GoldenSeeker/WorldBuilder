using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorldBuilder.Infrastructure.Persistence;

namespace WorldBuilder.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<AppUser> _users;
    private readonly SignInManager<AppUser> _signIn;

    public AccountController(UserManager<AppUser> users, SignInManager<AppUser> signIn)
    {
        _users = users;
        _signIn = signIn;
    }

    [HttpGet] public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string email, string password, string displayName)
    {
        var user = new AppUser { Email = email, UserName = email, DisplayName = displayName };
        var result = await _users.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            ViewBag.Errors = result.Errors.Select(e => e.Description).ToList();
            return View();
        }
        await _signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet] public IActionResult Login() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        var result = await _signIn.PasswordSignInAsync(email, password, false, false);
        if (!result.Succeeded)
        {
            ViewBag.Error = "Invalid login";
            return View();
        }
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}