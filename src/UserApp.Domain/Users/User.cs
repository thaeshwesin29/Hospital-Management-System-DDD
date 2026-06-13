using System;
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
    
    // Avatar profile picture storage reference path
    public string? ImagePath { get; private set; }
    
    // Two-Factor Multi-Authentication parameters
    public bool IsTwoFactorEnabled { get; private set; }
    public string? TwoFactorSecret { get; private set; }
    
    // 🔥 UPDATED: Encapsulated setters for proper Domain-Driven Design protection
    public string? ResetToken { get; private set; }
    public DateTime? ResetTokenExpiry { get; private set; }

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

    public void UpdateAvatar(string? imagePath)
    {
        ImagePath = imagePath;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash cannot be empty.");

        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    // 🔥 ADDED METHOD 1: Generates reset parameters through the domain boundary
    public void SetPasswordResetToken(string token, int validHours = 2)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Reset token value cannot be empty.");

        ResetToken = token;
        ResetTokenExpiry = DateTime.UtcNow.AddHours(validHours);
        UpdatedAt = DateTime.UtcNow;
    }

    // 🔥 ADDED METHOD 2: Applies changes and automatically burns/clears out used tokens 
    public void CompletePasswordReset(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("New password hash cannot be empty.");

        PasswordHash = newPasswordHash;
        
        // Burn values immediately so tokens are strictly single-use only
        ResetToken = null;
        ResetTokenExpiry = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void EnableTwoFactor(string secret)
    {
        IsTwoFactorEnabled = true;
        TwoFactorSecret = secret;
        UpdatedAt = DateTime.UtcNow;
    }

    public void DisableTwoFactor()
    {
        IsTwoFactorEnabled = false;
        TwoFactorSecret = null;
        UpdatedAt = DateTime.UtcNow;
    }
}