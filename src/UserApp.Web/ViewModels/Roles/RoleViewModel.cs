namespace UserApp.Web.ViewModels.Roles;

public class RoleViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<string> Permissions { get; set; } = new();
}