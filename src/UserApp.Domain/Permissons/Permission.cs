using UserApp.Domain.Common;

namespace UserApp.Domain.Permissions;

public class Permission : Entity<Guid>
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }

}