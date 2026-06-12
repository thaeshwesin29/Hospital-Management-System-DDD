using UserApp.Domain.Common;

namespace UserApp.Domain.Roles;

public interface IRoleRepository : IBaseRepository<Role>
{
    Task<Role?> GetByNameAsync(string name);
    Task<List<string>> GetPermissionsByRoleId(Guid roleId);
}
