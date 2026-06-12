using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserApp.Application.Common;
using UserApp.Application.Permissions.Interfaces;
using UserApp.Domain.Permissions;
using UserApp.Domain.Roles;

namespace UserApp.Application.Permissions;

public class PermissionService : BaseService<Permission>, IPermissionService
{
    private readonly IPermissionRepository _permissionRepo;
    private readonly IRolePermissionRepository _rolePermissionRepo;

    public PermissionService(
        IPermissionRepository permissionRepo,
        IRolePermissionRepository rolePermissionRepo)
        : base(permissionRepo)
    {
        _permissionRepo = permissionRepo;
        _rolePermissionRepo = rolePermissionRepo;
    }

    public Task<Permission?> GetByNameAsync(string name)
    {
        return _permissionRepo.GetByNameAsync(name);
    }

    public async Task AssignToRole(Guid roleId, Guid permissionId)
    {
        var entity = new RolePermission
        {
            RoleId = roleId,
            PermissionId = permissionId
        };

        await _rolePermissionRepo.AddAsync(entity);
        await _rolePermissionRepo.SaveChangesAsync();
    }

    // =========================================================
    // CHECK ROLE PERMISSION
    // =========================================================
    public async Task<bool> RoleHasPermission(string roleName, string permissionName)
    {
        var assignments = await _rolePermissionRepo.GetAssignmentsWithNoFiltersAsync();

        if (assignments == null || !assignments.Any())
            return false;

        return assignments.Any(rp =>
            rp.Role != null &&
            rp.Role.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase) &&
            rp.Permission != null &&
            rp.Permission.Name.Equals(permissionName, StringComparison.OrdinalIgnoreCase));
    }

    // =========================================================
    // GET ROLE PERMISSIONS
    // =========================================================
public async Task<List<Guid>> GetRolePermissions(Guid roleId)
{
    var data = await _rolePermissionRepo.ListAsync(0, int.MaxValue);

    return data
        .Where(x => x.RoleId == roleId)
        .Select(x => x.PermissionId)
        .ToList();
}

    // =========================================================
    // UPDATE ROLE PERMISSIONS (IMPORTANT MISSING PART)
    // =========================================================
    public async Task UpdateRolePermissions(Guid roleId, List<Guid> permissionIds)
{
    var existing = await _rolePermissionRepo.ListAsync(0, int.MaxValue);

    var toDelete = existing.Where(x => x.RoleId == roleId).ToList();

    foreach (var item in toDelete)
        _rolePermissionRepo.Remove(item);

    foreach (var pid in permissionIds)
    {
        await _rolePermissionRepo.AddAsync(new RolePermission
        {
            RoleId = roleId,
            PermissionId = pid
        });
    }

    await _rolePermissionRepo.SaveChangesAsync();
}
}