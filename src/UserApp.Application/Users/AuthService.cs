using UserApp.Application.Users.DTOs;
using UserApp.Application.Users.Interfaces;
using UserApp.Domain.Users;
using UserApp.Domain.Roles;
using UserApp.Domain.Common;
using UserApp.Application.Common.Interfaces;

namespace UserApp.Application.Users;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _hasher;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IRoleRepository _roleRepository;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher hasher,
        IRefreshTokenRepository refreshTokenRepository,
        IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _hasher = hasher;
        _refreshTokenRepository = refreshTokenRepository;
        _roleRepository = roleRepository;
    }

    // ==========================================
    // REGISTER
    // ==========================================
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = Email.Create(dto.Email);

        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
        if (existingUser != null)
            throw new Exception("Email already exists");

        var role = await _roleRepository.GetByNameAsync("User");
        if (role == null)
            throw new Exception("Role 'User' not found. Please seed roles.");

        var hashedPassword = _hasher.Hash(dto.Password);

        var user = User.Create(
            email,
            dto.FullName,
            hashedPassword,
            role.Id
        );

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        // 🔥 FIX: generate tokens BEFORE return
        var accessToken = GenerateFakeJwt(user);
        var refreshToken = await CreateRefreshTokenAsync(user.Id);

        return new AuthResponseDto(
            AccessToken: accessToken,
            Email: user.Email.Value,
            FullName: user.FullName,
            Role: role.Name,
            RoleId: role.Id,
            RefreshToken: refreshToken.Token
        );
    }

    // ==========================================
    // LOGIN
    // ==========================================
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null)
            return null;

        var isValid = _hasher.Verify(dto.Password, user.PasswordHash);
        if (!isValid)
            return null;

        var accessToken = GenerateFakeJwt(user);
        var refreshToken = await CreateRefreshTokenAsync(user.Id);

        return new AuthResponseDto(
            AccessToken: accessToken,
            Email: user.Email.Value,
            FullName: user.FullName,
            Role: user.Role?.Name ?? "Unknown",
            RoleId: user.RoleId,
            RefreshToken: refreshToken.Token
        );
    }

    // ==========================================
    // REFRESH TOKEN
    // ==========================================
    public async Task<RefreshToken> CreateRefreshTokenAsync(Guid userId)
    {
        var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

        var refreshToken = new RefreshToken
        {
            UserId = userId,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        };

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveAsync();
        return refreshToken;
    }

    public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
    {
        return await _refreshTokenRepository.GetByTokenAsync(token);
    }

    public async Task RevokeRefreshTokenAsync(string token)
    {
        var existing = await _refreshTokenRepository.GetByTokenAsync(token);

        if (existing != null)
        {
            existing.IsRevoked = true;
            await _refreshTokenRepository.SaveAsync();
        }
    }

    // ==========================================
    // PERMISSIONS
    // ==========================================
    public async Task<List<string>> GetPermissionsByRoleId(Guid roleId)
    {
        return await _roleRepository.GetPermissionsByRoleId(roleId);
    }

    // ==========================================
    // JWT (TEMP)
    // ==========================================
    private string GenerateFakeJwt(User user)
    {
        return $"FAKE-JWT-TOKEN-{user.Id}";
    }
}