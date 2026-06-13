namespace UserApp.Web.ViewModels;

public class ProfileViewModel
{
    // ✅ FIX: Changed from 'int' to 'Guid' to match the Domain Profile ID
    public Guid Id { get; set; }

    // ✅ Warning Fix: Initialized to string.Empty to remove the CS8618 warning
    public string Name { get; set; } = string.Empty;

    public string? ImagePath { get; set; } 

    public string Email { get; set; } = string.Empty;
}