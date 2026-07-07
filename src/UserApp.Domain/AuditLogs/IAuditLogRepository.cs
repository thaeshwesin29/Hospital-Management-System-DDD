using UserApp.Domain.Common;

namespace UserApp.Domain.AuditLogs;

public interface IAuditLogRepository : IBaseRepository<AuditLog>
{
    Task<List<AuditLog>> GetByEntityAsync(string entityName, Guid entityId);
}
