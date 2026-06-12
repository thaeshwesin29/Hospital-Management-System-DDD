using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using UserApp.Application.Users.DTOs;
using UserApp.Application.Users.Interfaces;
using UserApp.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
namespace UserApp.Web.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    // =========================
    // REGISTER
    // =========================
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        try
        {
            var dto = new RegisterDto(
                vm.Email,
                vm.FullName,
                vm.Password,
                Guid.Empty
            );

            await _authService.RegisterAsync(dto);

            return RedirectToAction(nameof(Login));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(vm);
        }
    }

    // =========================
    // LOGIN (FIXED COOKIE AUTH)
    // =========================
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var result = await _authService.LoginAsync(new LoginDto(vm.Email, vm.Password));

        if (result == null)
        {
            ModelState.AddModelError("", "Invalid email or password");
            return View(vm);
        }

        // ================================
        // 🔥 COOKIE AUTH FIX
        // ================================
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, result.RoleId.ToString()), // or UserId
            new Claim(ClaimTypes.Name, result.FullName),
            new Claim(ClaimTypes.Email, result.Email),
            new Claim(ClaimTypes.Role, result.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
            });

        // ================================
        // SAFE REDIRECT (PREVENT LOOP ISSUES)
        // ================================
        return RedirectToAction("Index", "Users");
    }

    // =========================
    // LOGOUT
    // =========================
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}