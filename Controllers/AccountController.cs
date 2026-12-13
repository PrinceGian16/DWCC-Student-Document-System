using System.Security.Claims;
using DWCC_Document_System.Data;
using DWCC_Document_System.Models;
using DWCC_Document_System.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace DWCC_Document_System.Controllers;
public class AccountController(ApplicationDbContext db, IPasswordHasher<AppUser> hasher) : Controller
{
    [HttpGet] public IActionResult Login() => View(new LoginViewModel());
    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == model.Email);
        if (user == null || user.AccountStatus != "Active" || hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
        { ModelState.AddModelError("", "Invalid email or password, or the account is inactive."); return View(model); }
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.UserId.ToString()), new(ClaimTypes.Name, user.FullName), new(ClaimTypes.Email, user.Email), new(ClaimTypes.Role, user.Role) };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Dashboard");
    }
    [HttpPost] [ValidateAntiForgeryToken] public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(); return RedirectToAction("Login"); }
    public IActionResult Denied() => View();
}
