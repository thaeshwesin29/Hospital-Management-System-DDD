namespace UserApp.Application.Users.DTOs;


public record RegisterDto(
    string Email,
    string FullName,
    string Password,
    Guid RoleId
);

public record LoginDto(
    string Email,
    string Password
);

public record AuthResponseDto(
    string AccessToken,
    string Email,
    string FullName,
    string Role,
    Guid RoleId,
    string? RefreshToken = null
);