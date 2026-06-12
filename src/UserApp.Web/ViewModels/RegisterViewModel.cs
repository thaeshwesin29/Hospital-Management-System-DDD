using System.ComponentModel.DataAnnotations;

namespace UserApp.Web.ViewModels;

public class RegisterViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    // 🔹 This property must exist so your Controller can read it!
    [Required]
    public Guid RoleId { get; set; } 
}