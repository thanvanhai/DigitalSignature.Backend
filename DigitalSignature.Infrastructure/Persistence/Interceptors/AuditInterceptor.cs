using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;
using System.Text.Json;
using DigitalSignature.Domain.Interfaces;
using DigitalSignature.Domain.Entities.Base;
using DigitalSignature.Application.Common.Interfaces;

namespace DigitalSignature.Infrastructure.Persistence.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;

    public AuditInterceptor(ICurrentUserService currentUserService)
    {
        _currentUserService = currentUserService;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var dbContext = eventData.Context;
        if (dbContext is null) return result;

        var auditLogs = CreateAuditLogs(dbContext);

        if (auditLogs.Any())
        {
            await dbContext.Set<AuditLog>().AddRangeAsync(auditLogs, cancellationToken);
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private List<AuditLog> CreateAuditLogs(DbContext context)
    {
        var auditLogs = new List<AuditLog>();
        var userId = _currentUserService.UserId;
        var username = _currentUserService.Username;
        var userEmail = _currentUserService.Email;

        var entries = context.ChangeTracker.Entries()
            .Where(e => e.Entity is not AuditLog &&
                       (e.State == EntityState.Added ||
                        e.State == EntityState.Modified ||
                        e.State == EntityState.Deleted))
            .ToList();

        foreach (var entry in entries)
        {
            var auditLog = new AuditLog
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Username = username,
                UserEmail = userEmail,
                EntityName = entry.Entity.GetType().Name,
                Action = GetAuditAction(entry.State),
                Timestamp = DateTime.UtcNow,
                IsSuccess = true
            };

            if (entry.Entity is BaseEntity baseEntity)
            {
                auditLog.EntityId = baseEntity.Id;
            }

            if (entry.State == EntityState.Modified)
            {
                var oldValues = new Dictionary<string, object?>();
                var newValues = new Dictionary<string, object?>();

                foreach (var property in entry.Properties)
                {
                    if (property.IsModified)
                    {
                        oldValues[property.Metadata.Name] = property.OriginalValue;
                        newValues[property.Metadata.Name] = property.CurrentValue;
                    }
                }

                auditLog.OldValues = JsonSerializer.Serialize(oldValues);
                auditLog.NewValues = JsonSerializer.Serialize(newValues);
            }
            else if (entry.State == EntityState.Added)
            {
                var newValues = entry.Properties.ToDictionary(
                    p => p.Metadata.Name,
                    p => p.CurrentValue
                );
                auditLog.NewValues = JsonSerializer.Serialize(newValues);
            }

            auditLogs.Add(auditLog);
        }

        return auditLogs;
    }

    private static AuditAction GetAuditAction(EntityState state) => state switch
    {
        EntityState.Added => AuditAction.Create,
        EntityState.Modified => AuditAction.Update,
        EntityState.Deleted => AuditAction.Delete,
        _ => AuditAction.Read
    };
}