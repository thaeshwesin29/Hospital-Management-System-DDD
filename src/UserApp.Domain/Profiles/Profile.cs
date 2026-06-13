using UserApp.Domain.Common;

namespace UserApp.Domain.Profiles;

public class Profile : Entity<Guid>
{
    public string Name { get; set; } = string.Empty;

    // Store image path (e.g., "/uploads/profiles/abc.jpg")
    public string? ImagePath { get; set; }
}