using UserApp.Domain.Common;

namespace UserApp.Domain.AuditLogs;

public class AuditLog : Entity<Guid>
{
    public string EntityName { get; private set; } = string.Empty;
    public string EntityId { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public string? Changes { get; private set; }
    public Guid ChangedBy { get; private set; }
    public string ChangedByUserName { get; private set; } = string.Empty;

    private AuditLog() { }

    public static AuditLog Create(string entityName, string entityId, string action,
        string? changes, Guid changedBy, string changedByUserName)
    {
        if (string.IsNullOrWhiteSpace(entityName))
            throw new ArgumentException("Entity name is required");
        if (string.IsNullOrWhiteSpace(entityId))
            throw new ArgumentException("Entity id is required");
        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("Action is required");

        return new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = entityName.Trim(),
            EntityId = entityId.Trim(),
            Action = action.Trim(),
            Changes = changes,
            ChangedBy = changedBy,
            ChangedByUserName = changedByUserName.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }
}
