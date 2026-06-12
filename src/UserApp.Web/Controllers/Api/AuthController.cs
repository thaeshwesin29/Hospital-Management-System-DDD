using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserApp.Application.Users.Interfaces;
using UserApp.Application.Roles.Interfaces;
using UserApp.Application.Common;
using UserApp.Domain.Users;

namespace UserApp.Web.Controllers.Api;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IAuthService _authService;
    private readonly IRoleService _roleService;
    private readonly IConfiguration _config;

    public AuthController(
        IUserService userService,
        IAuthService authService,
        IRoleService roleService,
        IConfiguration config)
    {
        _userService = userService;
        _authService = authService;
        _roleService = roleService;
        _config = config;
    }

    // ================= LOGIN =================
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _userService.ValidateUserAsync(req.Email, req.Password);

        if (user is null)
            return Unauthorized(ApiResponse<object>.Fail("Invalid credentials"));

        var accessToken = GenerateToken(user);

        var refreshToken = await _authService.CreateRefreshTokenAsync(user.Id);

        return Ok(ApiResponse<object>.Ok(new
        {
            access_token = accessToken,
            refresh_token = refreshToken.Token,
            user = new
            {
                id = user.Id,
                email = user.Email.Value,
                fullName = user.FullName,
                role = user.Role.Name   // ✅ FIXED
            }
        }, "Login successful"));
    }

    // ================= REGISTER =================
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var role = await _roleService.GetByNameAsync("User");

        if (role is null)
            return BadRequest(ApiResponse<object>.Fail("Role not found"));

        var user = await _userService.CreateAsync(
            req.Email,
            req.FullName,
            req.Password,
            role.Id
        );

        return Ok(ApiResponse<object>.Ok(new
        {
            userId = user.Id,
            email = user.Email,
            fullName = user.FullName,
            role = role.Name
        }, "User registered"));
    }

    // ================= REFRESH =================
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] string refreshToken)
    {
        var stored = await _authService.GetRefreshTokenAsync(refreshToken);

        if (stored is null || stored.IsRevoked || stored.ExpiresAt <= DateTime.UtcNow)
            return Unauthorized(ApiResponse<object>.Fail("Invalid refresh token"));

        var user = await _userService.GetByIdAsync(stored.UserId);

        if (user is null)
            return Unauthorized(ApiResponse<object>.Fail("User not found"));

        var newToken = GenerateToken(user);

        return Ok(ApiResponse<object>.Ok(new
        {
            access_token = newToken
        }, "Token refreshed"));
    }

    // ================= LOGOUT =================
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] string refreshToken)
    {
        await _authService.RevokeRefreshTokenAsync(refreshToken);

        return Ok(ApiResponse<object>.Ok(new { }, "Logged out"));
    }

    // ================= JWT =================
    private string GenerateToken(User user)
    {
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
         var roleName = user.Role?.Name ?? "User"; // 🔥 SAFE GUARD

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email.Value),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

            // 🔥 ADD THIS LINE
        new Claim(ClaimTypes.Role, user.Role.Name)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            )
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// DTOs
public record LoginRequest(string Email, string Password);
public record RegisterRequest(string Email, string FullName, string Password);