using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace UserApp.Web.ViewModels;

public class EditProfileViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    // 🖼️ IMAGE UPLOAD FIELDS
    public string? ImagePath { get; set; } // Shows current avatar
    
    [Display(Name = "Profile Picture")]
    public IFormFile? ProfileImage { get; set; } // Accepts new file input

    // Password fields remain the same below...
    public string? CurrentPassword { get; set; }
    public string? NewPassword { get; set; }
    public string? ConfirmPassword { get; set; }

    // ✅ Add these properties to your existing view model
    public bool IsTwoFactorEnabled { get; set; }
    public string? TwoFactorSecret { get; set; }
    public string? TwoFactorQrCodeUrl { get; set; }

    [Display(Name = "6-Digit Verification Code")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "Code must be exactly 6 digits.")]
    public string? TwoFactorVerificationCode { get; set; }
}