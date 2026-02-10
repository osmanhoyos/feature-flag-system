using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Interceptor for automatic audit logging of entity changes
/// </summary>
public class AuditInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
        {
            AddAuditLogs(eventData.Context);
        }
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            AddAuditLogs(eventData.Context);
        }
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void AddAuditLogs(DbContext context)
    {
        var entries = context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added ||
                       e.State == EntityState.Modified ||
                       e.State == EntityState.Deleted)
            .Where(e => e.Entity is not AuditLog)
            .ToList();

        foreach (var entry in entries)
        {
            var auditLog = CreateAuditLog(entry);
            if (auditLog != null)
            {
                context.Add(auditLog);
            }
        }
    }

    private AuditLog? CreateAuditLog(EntityEntry entry)
    {
        var entityName = entry.Entity.GetType().Name;
        var action = entry.State switch
        {
            EntityState.Added => "CREATE",
            EntityState.Modified => "UPDATE",
            EntityState.Deleted => "DELETE",
            _ => null
        };

        if (action == null)
            return null;

        var entityIdStr = GetEntityId(entry);
        var entityId = Guid.TryParse(entityIdStr, out var parsedId) ? parsedId : Guid.Empty;
        var changes = GetChanges(entry);

        return new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityType = entityName,
            EntityId = entityId,
            Action = action,
            Changes = changes,
            UserId = "system",
            UserName = "system",
            Timestamp = DateTime.UtcNow,
            IpAddress = "system"
        };
    }

    private string GetEntityId(EntityEntry entry)
    {
        var keyProperty = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
        return keyProperty?.CurrentValue?.ToString() ?? "unknown";
    }

    private string GetChanges(EntityEntry entry)
    {
        var changes = new Dictionary<string, object?>();

        if (entry.State == EntityState.Added)
        {
            foreach (var property in entry.Properties)
            {
                if (property.CurrentValue != null)
                {
                    changes[property.Metadata.Name] = property.CurrentValue;
                }
            }
        }
        else if (entry.State == EntityState.Modified)
        {
            foreach (var property in entry.Properties)
            {
                if (property.IsModified)
                {
                    changes[property.Metadata.Name] = new
                    {
                        OldValue = property.OriginalValue,
                        NewValue = property.CurrentValue
                    };
                }
            }
        }
        else if (entry.State == EntityState.Deleted)
        {
            foreach (var property in entry.Properties)
            {
                if (property.OriginalValue != null)
                {
                    changes[property.Metadata.Name] = property.OriginalValue;
                }
            }
        }

        return JsonSerializer.Serialize(changes);
    }
}
