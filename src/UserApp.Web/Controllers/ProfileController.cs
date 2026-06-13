using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtpNet; // Required for reliable Base32 and TOTP generation
using UserApp.Application.Users.Interfaces; 
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IUserService _userService;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public ProfileController(IUserService userService, IWebHostEnvironment webHostEnvironment)
    {
        _userService = userService;
        _webHostEnvironment = webHostEnvironment;
    }

    /// <summary>
    /// Displays the logged-in user's profile card details.
    /// URL: /Profile/MyProfile
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> MyProfile()
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;

        if (string.IsNullOrEmpty(userEmail))
        {
            return RedirectToAction("Login", "Account");
        }

        var currentUser = await _userService.GetByEmailAsync(userEmail);
        if (currentUser == null)
        {
            return NotFound("User profile records could not be found.");
        }

        var viewModel = new ProfileViewModel
        {
            Id = currentUser.Id,
            Name = currentUser.FullName,
            Email = currentUser.Email?.Value ?? string.Empty,
            ImagePath = currentUser.ImagePath // Maps domain property to the UI layout
        };

        return View("Details", viewModel);
    }

    /// <summary>
    /// Loads the edit profile and credentials form.
    /// URL: /Profile/Edit/{id}
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        var currentUser = await _userService.GetByEmailAsync(userEmail!);
        
        if (currentUser == null || currentUser.Id != id) 
        {
            return Forbid();
        }

        var viewModel = new EditProfileViewModel
        {
            Id = currentUser.Id,
            FullName = currentUser.FullName,
            ImagePath = currentUser.ImagePath,
            IsTwoFactorEnabled = currentUser.IsTwoFactorEnabled // Ensure this maps from your domain
        };

        return View(viewModel);
    }

    /// <summary>
    /// Processes the updates for profile picture, full name, and passwords.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        if (!ModelState.IsValid) 
        {
            return View(model);
        }

        var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        var currentUser = await _userService.GetByEmailAsync(userEmail!);
        
        if (currentUser == null || currentUser.Id != model.Id) 
        {
            return Forbid();
        }

        // 🖼️ 1. PROCESS FILE UPLOAD IF PROVIDED
        if (model.ProfileImage != null && model.ProfileImage.Length > 0)
        {
            string rootPath = _webHostEnvironment.WebRootPath ?? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot");
            string uploadFolder = Path.Combine(rootPath, "images", "profiles");
            
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.ProfileImage.FileName);
            string filePath = Path.Combine(uploadFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.ProfileImage.CopyToAsync(fileStream);
            }

            string savedBrowserUrlPath = "/images/profiles/" + uniqueFileName;
            currentUser.UpdateAvatar(savedBrowserUrlPath);
        }

        // 🔐 2. PROCESS PASSWORD CHANGE
        if (!string.IsNullOrEmpty(model.CurrentPassword) || !string.IsNullOrEmpty(model.NewPassword))
        {
            if (string.IsNullOrEmpty(model.CurrentPassword) || string.IsNullOrEmpty(model.NewPassword))
            {
                ModelState.AddModelError(string.Empty, "To complete a password adjustment, please fill out Current, New, and Confirm inputs.");
                return View(model);
            }

            bool isCurrentPasswordValid = BCrypt.Net.BCrypt.Verify(model.CurrentPassword, currentUser.PasswordHash);
            if (!isCurrentPasswordValid)
            {
                ModelState.AddModelError("CurrentPassword", "The current password you entered is incorrect.");
                return View(model);
            }

            string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            currentUser.ChangePassword(newPasswordHash);
        }

        // ✏️ 3. MODIFY REMAINING GENERAL ATTRIBUTES
        currentUser.UpdateProfile(model.FullName);

        await _userService.UpdateAsync(currentUser); 

        TempData["SuccessMessage"] = "Account profile changes applied successfully.";
        return RedirectToAction("MyProfile");
    }

    /// <summary>
    /// 1. Generates a valid Base32 security key and creates the configuration QR link.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Setup2FA(EditProfileViewModel model)
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        var currentUser = await _userService.GetByEmailAsync(userEmail!);
        if (currentUser == null) return Forbid();

        // Generate a 160-bit cryptographically secure random key (standard for TOTP)
        byte[] secretBytes = KeyGeneration.GenerateRandomKey(20);
        
        // Encode the bytes using standard Base32 (Crucial for authenticator app compatibility)
        string secret = Base32Encoding.ToString(secretBytes); 
        
        // Setup metadata for Google / Microsoft Authenticator app displays
        string issuer = "HIMS_HospitalSystem";
        string formattedIdentityUri = $"otpauth://totp/{Uri.EscapeDataString(issuer)}:{Uri.EscapeDataString(userEmail!)}?secret={secret}&issuer={Uri.EscapeDataString(issuer)}";
        
        // Generate the QR representation string via an external CDN helper API
        string qrCodeUrl = $"https://api.qrserver.com/v1/create-qr-code/?size=180x180&data={Uri.EscapeDataString(formattedIdentityUri)}";

        // Preserve form state while rendering setup components
        model.FullName = currentUser.FullName;
        model.ImagePath = currentUser.ImagePath;
        model.TwoFactorSecret = secret;
        model.TwoFactorQrCodeUrl = qrCodeUrl;
        model.IsTwoFactorEnabled = currentUser.IsTwoFactorEnabled;

        return View("Edit", model);
    }

    /// <summary>
    /// 2. Verifies the authenticators live token math to activate security status.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enable2FA(EditProfileViewModel model)
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        var currentUser = await _userService.GetByEmailAsync(userEmail!);
        if (currentUser == null) return Forbid();

        if (string.IsNullOrEmpty(model.TwoFactorVerificationCode) || string.IsNullOrEmpty(model.TwoFactorSecret))
        {
            ModelState.AddModelError("TwoFactorVerificationCode", "Please supply your app verification code.");
            return View("Edit", model);
        }

        try
        {
            // Convert the alphanumeric Base32 secret text back into raw byte segments
            byte[] secretBytes = Base32Encoding.ToBytes(model.TwoFactorSecret);
            
            // Sync time interval window matching the Authenticator framework
            var totp = new Totp(secretBytes);
            
            // Match token against current UTC system time clocks
            bool isCodeValid = totp.VerifyTotp(model.TwoFactorVerificationCode, out long timeStepMatched);

            if (isCodeValid)
            {
                currentUser.EnableTwoFactor(model.TwoFactorSecret);
                await _userService.UpdateAsync(currentUser);
                
                TempData["SuccessMessage"] = "Two-factor protection initialized successfully!";
                return RedirectToAction("Edit", new { id = currentUser.Id });
            }
        }
        catch (Exception)
        {
            ModelState.AddModelError("TwoFactorVerificationCode", "Failed to parse system validation array.");
            return View("Edit", model);
        }

        // If validation falls through, re-apply state data so QR displays don't break on page reload
        string issuer = "HIMS_HospitalSystem";
        string formattedIdentityUri = $"otpauth://totp/{Uri.EscapeDataString(issuer)}:{Uri.EscapeDataString(userEmail!)}?secret={model.TwoFactorSecret}&issuer={Uri.EscapeDataString(issuer)}";
        
        model.TwoFactorQrCodeUrl = $"https://api.qrserver.com/v1/create-qr-code/?size=180x180&data={Uri.EscapeDataString(formattedIdentityUri)}";
        model.FullName = currentUser.FullName;
        model.ImagePath = currentUser.ImagePath;

        ModelState.AddModelError("TwoFactorVerificationCode", "Validation failed. Code is incorrect or has expired.");
        return View("Edit", model);
    }

    /// <summary>
    /// 3. Clear 2FA system settings safely.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Disable2FA(EditProfileViewModel model)
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        var currentUser = await _userService.GetByEmailAsync(userEmail!);
        if (currentUser == null) return Forbid();

        currentUser.DisableTwoFactor();
        await _userService.UpdateAsync(currentUser);

        TempData["SuccessMessage"] = "Two-factor layers cleared out safely.";
        return RedirectToAction("Edit", new { id = currentUser.Id });
    }
}