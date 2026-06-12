using Microsoft.EntityFrameworkCore;
using UserApp.Domain.Roles;
using UserApp.Infrastructure.Persistence;
using UserApp.Domain.Permissions;

namespace UserApp.Infrastructure.Persistence.Repositories;

public class RoleRepository : BaseRepository<Role>, IRoleRepository
{
    public RoleRepository(AppDbContext db) : base(db) { }

    public async Task<Role?> GetByNameAsync(string name)
    {
        return await _db.Set<Role>()
            .FirstOrDefaultAsync(r => r.Name == name);
    }

    public async Task<List<string>> GetPermissionsByRoleId(Guid roleId)
    {
        return await _db.RolePermissions
            .Where(x => x.RoleId == roleId)
            .Include(x => x.Permission)
            .Select(x => x.Permission.Name)
            .ToListAsync();
    }
    public async Task<List<Guid>> GetPermissionIdsByRoleId(Guid roleId)
{
    return await _db.RolePermissions
        .Where(x => x.RoleId == roleId)
        .Select(x => x.PermissionId)
        .ToListAsync();
}
}