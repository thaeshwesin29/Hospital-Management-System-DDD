using Microsoft.EntityFrameworkCore;
using UserApp.Domain.AuditLogs;

namespace UserApp.Infrastructure.Persistence.Repositories;

public class AuditLogRepository : BaseRepository<AuditLog>, IAuditLogRepository
{
    public AuditLogRepository(AppDbContext db) : base(db) { }

    public async Task<List<AuditLog>> GetByEntityAsync(string entityName, Guid entityId)
    {
        return await Entities
            .Where(x => x.EntityName == entityName && x.EntityId == entityId.ToString())
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}
