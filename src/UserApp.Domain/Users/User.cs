using UserApp.Domain.Common;
using UserApp.Domain.Roles;

namespace UserApp.Domain.Users;

public class User : Entity<Guid>, IAggregateRoot
{
    public Email Email { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserStatus Status { get; private set; }

    // ================= ROLE =================
    public Guid RoleId { get; private set; }
    public Role Role { get; private set; } = default!;

    private User() { }

    public static User Create(
        Email email,
        string fullName,
        string passwordHash,
        Guid roleId)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required");

        if (roleId == Guid.Empty)
            throw new ArgumentException("Role is required");

        return new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FullName = fullName.Trim(),
            PasswordHash = passwordHash,
            RoleId = roleId,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void ChangeEmail(Email email)
    {
        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(string fullName)
    {
        FullName = fullName.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}