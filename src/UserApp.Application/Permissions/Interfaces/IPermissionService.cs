using UserApp.Application.Common;
using UserApp.Domain.Permissions;

namespace UserApp.Application.Permissions.Interfaces;

public interface IPermissionService : IBaseService<Permission>
{
    Task AssignToRole(Guid roleId, Guid permissionId);


    Task<List<Guid>> GetRolePermissions(Guid roleId);

    Task UpdateRolePermissions(Guid roleId, List<Guid> permissionIds);

    Task<bool> RoleHasPermission(string roleName, string permissionName);
}