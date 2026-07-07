using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using UserApp.Domain.AuditLogs;

namespace UserApp.Infrastructure.Persistence;

public class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private List<AuditEntryCapture>? _pending;

    public AuditSaveChangesInterceptor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        var context = eventData.Context;
        if (context != null)
            _pending = CaptureEntries(context);

        return base.SavingChangesAsync(eventData, result, ct);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken ct = default)
    {
        var context = eventData.Context;
        if (context == null)
            return result;

        var captured = _pending;
        _pending = null;

        if (captured == null || captured.Count == 0)
            return result;

        var httpContext = _httpContextAccessor.HttpContext;
        var userId = Guid.TryParse(httpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : Guid.Empty;
        var userName = httpContext?.User.FindFirst(ClaimTypes.Name)?.Value ?? "System";

        var auditEntries = new List<AuditLog>();

        foreach (var c in captured)
        {
            string entityId;

            if (c.State == EntityState.Deleted)
            {
                entityId = c.KeyValue ?? "?";
            }
            else
            {
                var entry = context.Entry(c.Entity);
                entityId = entry.Property(c.KeyName).CurrentValue?.ToString() ?? "?";
            }

            auditEntries.Add(AuditLog.Create(
                c.Entity.GetType().Name,
                entityId,
                c.Action,
                c.Changes,
                userId,
                userName));
        }

        if (auditEntries.Count > 0)
        {
            foreach (var log in auditEntries)
                context.Set<AuditLog>().Add(log);

            await context.SaveChangesAsync(ct);
        }

        return result;
    }

    private static List<AuditEntryCapture> CaptureEntries(DbContext context)
    {
        var captured = new List<AuditEntryCapture>();

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.Entity is AuditLog)
                continue;

            if (entry.State != EntityState.Added &&
                entry.State != EntityState.Modified &&
                entry.State != EntityState.Deleted)
                continue;

            var keyName = entry.Metadata.FindPrimaryKey()?.Properties.FirstOrDefault()?.Name;
            string? keyValue = null;

            if (keyName != null)
            {
                keyValue = entry.Property(keyName).CurrentValue?.ToString();
                if (keyValue == Guid.Empty.ToString())
                    keyValue = null;
            }

            string action;
            string? changes;

            switch (entry.State)
            {
                case EntityState.Added:
                    action = "Created";
                    changes = SerializeChanges(entry);
                    break;
                case EntityState.Modified:
                    action = "Updated";
                    changes = SerializeChanges(entry);
                    break;
                case EntityState.Deleted:
                    action = "Deleted";
                    changes = null;
                    break;
                default:
                    continue;
            }

            captured.Add(new AuditEntryCapture
            {
                Entity = entry.Entity,
                State = entry.State,
                KeyName = keyName ?? "Id",
                KeyValue = keyValue,
                Action = action,
                Changes = changes
            });
        }

        return captured;
    }

    private static string? SerializeChanges(EntityEntry entry)
    {
        var changes = new Dictionary<string, object?>();
        foreach (var prop in entry.Properties)
        {
            if (prop.Metadata.IsPrimaryKey())
                continue;

            if (entry.State == EntityState.Modified)
            {
                var original = prop.OriginalValue;
                var current = prop.CurrentValue;
                if (!Equals(original, current))
                {
                    changes[prop.Metadata.Name] = new { From = original, To = current };
                }
            }
            else if (entry.State == EntityState.Added)
            {
                changes[prop.Metadata.Name] = prop.CurrentValue;
            }
        }
        return changes.Count > 0 ? JsonSerializer.Serialize(changes) : null;
    }

    private class AuditEntryCapture
    {
        public object Entity { get; set; } = null!;
        public EntityState State { get; set; }
        public string KeyName { get; set; } = "Id";
        public string? KeyValue { get; set; }
        public string Action { get; set; } = "";
        public string? Changes { get; set; }
    }
}
