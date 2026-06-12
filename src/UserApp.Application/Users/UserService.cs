using UserApp.Application.Users.Interfaces;
using UserApp.Domain.Users;
using UserApp.Domain.Roles;
using UserApp.Application.Common;
using UserApp.Application.Users.DTOs;
using UserApp.Application.Common.Interfaces;
namespace UserApp.Application.Users
{
    public class UserService : BaseService<User>, IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHasher _hasher;

        public UserService(
            IUserRepository repo,
            IRoleRepository roleRepository,
            IPasswordHasher hasher)
            : base(repo)
        {
            _userRepo = repo;
            _roleRepository = roleRepository;
            _hasher = hasher;
        }

        // ============================
        // CREATE USER (WITH ROLE)
        // ============================
        public async Task<UserDto> CreateAsync(
            string email,
            string fullName,
            string password,
            Guid roleId)
        {
            var emailVo = Email.Create(email);

            var existingUser = await _userRepo.GetByEmailAsync(emailVo.Value);
            if (existingUser != null)
                throw new InvalidOperationException("Email already in use");

            // ✅ FIX: use roleId (NOT hardcoded "User")
            var role = await _roleRepository.GetByIdAsync(roleId);

            if (role == null)
            // {
            //     throw new InvalidOperationException("Invalid role selected");
            // }
            {
                    throw new Exception($"Role not found: {roleId}");

            }
            var user = User.Create(
                emailVo,
                fullName,
                _hasher.Hash(password),
                role.Id
            );

            await AddAsync(user);
            await SaveAsync();

            return new UserDto(
                user.Id,
                user.Email.Value,
                user.FullName,
                role.Name,
                user.Status.ToString(),
                user.CreatedAt
            );
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            return _userRepo.GetByEmailAsync(email);
        }

        public async Task<User?> ValidateUserAsync(string email, string password)
        {
            var user = await GetByEmailAsync(email);
            if (user == null) return null;

            return _hasher.Verify(password, user.PasswordHash)
                ? user
                : null;
        }
    }
}