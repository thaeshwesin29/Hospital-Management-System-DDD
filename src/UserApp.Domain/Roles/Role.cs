using UserApp.Domain.Common;

namespace UserApp.Domain.Roles;

public class Role : Entity<Guid>
{
    public string Name { get; set; } = string.Empty;

    // 🚀 ADDED: Navigation property to link Roles to their Permissions via the join table
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}