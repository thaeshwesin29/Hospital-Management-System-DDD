using UserApp.Application.Common;
using UserApp.Application.AuditLogs.Interfaces;
using UserApp.Domain.AuditLogs;

namespace UserApp.Application.AuditLogs;

public class AuditLogService : BaseService<AuditLog>, IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepo;

    public AuditLogService(IAuditLogRepository repo) : base(repo)
    {
        _auditLogRepo = repo;
    }

    public async Task LogAsync(string entityName, string entityId, string action,
        string? changes, Guid changedBy, string changedByUserName)
    {
        var log = AuditLog.Create(entityName, entityId, action, changes, changedBy, changedByUserName);
        await _auditLogRepo.AddAsync(log);
        await _auditLogRepo.SaveChangesAsync();
    }

    public async Task<List<AuditLog>> GetByEntityAsync(string entityName, Guid entityId)
        => await _auditLogRepo.GetByEntityAsync(entityName, entityId);
}
