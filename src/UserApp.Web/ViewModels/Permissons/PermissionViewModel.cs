namespace UserApp.Web.ViewModels;
using UserApp.Web.ViewModels.Roles;
public class PermissionViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;

    // UI ONLY (Role assignment)
    public List<RoleLookupViewModel> AvailableRoles { get; set; } = new();

    public List<Guid> SelectedRoleIds { get; set; } = new();
}