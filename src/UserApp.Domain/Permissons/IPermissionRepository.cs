using UserApp.Domain.Common;

namespace UserApp.Domain.Permissions;

public interface IPermissionRepository : IBaseRepository<Permission>
{
    Task<Permission?> GetByNameAsync(string name);
}