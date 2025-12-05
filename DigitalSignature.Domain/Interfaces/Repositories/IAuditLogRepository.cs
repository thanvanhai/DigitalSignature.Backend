// ============================================
// 8. IAuditLogRepository.cs (Optional - for audit trail)
// ============================================
using DigitalSignature.Domain.Entities;

namespace DigitalSignature.Domain.Interfaces.Repositories;

public interface IAuditLogRepository
{
    Task AddLogAsync(AuditLog log, CancellationToken cancellationToken = default);
    Task<List<AuditLog>> GetLogsAsync(Guid entityId, string entityType, CancellationToken cancellationToken = default);
    Task<List<AuditLog>> GetUserLogsAsync(Guid userId, CancellationToken cancellationToken = default);
}