namespace UserApp.Web.ViewModels.Roles;

public class RolePermissionAssignmentViewModel
{
    public Guid RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;

    public List<PermissionCheckItem> Permissions { get; set; } = new();
}