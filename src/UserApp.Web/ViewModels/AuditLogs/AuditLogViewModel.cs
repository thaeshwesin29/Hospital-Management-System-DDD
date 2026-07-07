namespace UserApp.Web.ViewModels.AuditLogs;

public class AuditLogViewModel
{
    public Guid Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Changes { get; set; }
    public Guid ChangedBy { get; set; }
    public string ChangedByUserName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
