using UserApp.Domain.Users;
using UserApp.Application.Common;
using UserApp.Application.Users.DTOs;

namespace UserApp.Application.Users.Interfaces
{
    public interface IUserService : IBaseService<User>
    {
        // ✅ FIXED: RoleId added
        Task<UserDto> CreateAsync(
            string email,
            string fullName,
            string password,
            Guid roleId);

        Task<User?> GetByEmailAsync(string email);
        Task<User?> ValidateUserAsync(string email, string password);
    }
}