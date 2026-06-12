namespace UserApp.Web.ViewModels.Roles;

public class PermissionCheckItem
{
    public Guid PermissionId { get; set; }
    public string PermissionName { get; set; } = string.Empty;
    public bool IsAssigned { get; set; }
}