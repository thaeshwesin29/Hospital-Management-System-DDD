using UserApp.Application.Common;
using UserApp.Domain.AuditLogs;

namespace UserApp.Application.AuditLogs.Interfaces;

public interface IAuditLogService : IBaseService<AuditLog>
{
    Task LogAsync(string entityName, string entityId, string action,
        string? changes, Guid changedBy, string changedByUserName);
    Task<List<AuditLog>> GetByEntityAsync(string entityName, Guid entityId);
}
