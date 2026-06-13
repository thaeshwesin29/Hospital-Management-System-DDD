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


 // ==========================================
// FORGOT PASSWORD (PUBLIC ACCESS ALLOWED)
// ==========================================
[HttpGet]
[AllowAnonymous] // 🔥 FIX: Allows guests to access this view without a login session cookie
public IActionResult ForgotPassword()
{
    return View();
}

[HttpPost]
[AllowAnonymous] // 🔥 FIX: Allows the form to post data back without requiring a login session
[ValidateAntiForgeryToken]
public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel vm)
{
    if (!ModelState.IsValid)
        return View(vm);

    string token = Guid.NewGuid().ToString();
    bool userExists = await _authService.GeneratePasswordResetTokenAsync(vm.Email, token);

    if (userExists)
    {
        string resetLink = Url.Action("ResetPassword", "Account", 
            new { token = token, email = vm.Email }, 
            Request.Scheme)!;

        System.Diagnostics.Debug.WriteLine($"Password Reset Link: {resetLink}");
    }

    ViewBag.Message = "If that email address exists in our system, a password recovery link has been dispatched to it.";
    return View();
}

// ==========================================
// RESET PASSWORD (PUBLIC ACCESS ALLOWED)
// ==========================================
[HttpGet]
[AllowAnonymous] // 🔥 FIX: Allows clicking the email link without being logged in
public IActionResult ResetPassword(string token, string email)
{
    if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
    {
        return RedirectToAction(nameof(Login));
    }

    var viewModel = new ResetPasswordViewModel { Token = token, Email = email };
    return View(viewModel);
}

[HttpPost]
[AllowAnonymous] // 🔥 FIX: Allows submitting the new password safely as a guest
[ValidateAntiForgeryToken]
public async Task<IActionResult> ResetPassword(ResetPasswordViewModel vm)
{
    if (!ModelState.IsValid)
        return View(vm);

    string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.NewPassword);
    bool isResetSuccessful = await _authService.ResetPasswordWithTokenAsync(vm.Email, vm.Token, newPasswordHash);

    if (!isResetSuccessful)
    {
        ModelState.AddModelError("", "The recovery token is invalid, expired, or corrupted.");
        return View(vm);
    }

    TempData["SuccessMessage"] = "Password updated successfully. Please log in using your new credentials.";
    return RedirectToAction(nameof(Login));
}
}