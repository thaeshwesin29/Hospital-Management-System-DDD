using UserApp.Domain.Permissions;  // 🔥 IMPORTANT
using UserApp.Domain.Common;

namespace UserApp.Domain.Roles;

public class RolePermission : Entity<Guid>
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = default!;

    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; } = default!;
}