// ============================================
// 3. SignRequestRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalSignature.Infrastructure.Repositories;

public class SignRequestRepository : GenericRepository<SignRequest>, ISignRequestRepository
{
    public SignRequestRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<SignRequest?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        SignRequest? result = await _dbSet
        .Include(sr => sr.Document)
        .Include(sr => sr.RequestedBy)
        .Include(sr => sr.Signer)
        .Include(sr => sr.Certificate)
        .Include(sr => sr.SignatureProvider)
        .Include(sr => sr.WorkflowStep)
        .FirstOrDefaultAsync(sr => sr.Id == id, cancellationToken);

        return result;
    }

    public async Task<List<SignRequest>> GetPendingSignRequestsForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(sr => sr.Document)
            .Include(sr => sr.RequestedBy)
            .Include(sr => sr.SignatureProvider)
            .Where(sr => sr.SignerUserId == userId &&
                        sr.Status == SignRequestStatus.Pending &&
                        (!sr.ExpiresAt.HasValue || sr.ExpiresAt.Value > DateTime.UtcNow))
            .OrderBy(sr => sr.SignatureOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<SignRequest>> GetSignRequestsByDocumentAsync(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(sr => sr.Signer)
            .Include(sr => sr.SignatureProvider)
            .Where(sr => sr.DocumentId == documentId)
            .OrderBy(sr => sr.SignatureOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<SignRequest?> GetByWorkflowStepAsync(
        Guid workflowStepId,
        CancellationToken cancellationToken = default)
    {
        SignRequest? result = await _dbSet
            .Include(sr => sr.Document)
            .Include(sr => sr.Signer)
            .FirstOrDefaultAsync(sr => sr.WorkflowStepId == workflowStepId, cancellationToken);
        return result;
    }

    public async Task<List<SignRequest>> GetExpiredSignRequestsAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Where(sr => sr.ExpiresAt.HasValue &&
                        sr.ExpiresAt.Value < now &&
                        sr.Status == SignRequestStatus.Pending)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> CanUserSignDocumentAsync(
        Guid userId,
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(sr => sr.SignerUserId == userId &&
                           sr.DocumentId == documentId &&
                           sr.Status == SignRequestStatus.Pending &&
                           (!sr.ExpiresAt.HasValue || sr.ExpiresAt.Value > DateTime.UtcNow),
                     cancellationToken);
    }

    public async Task<SignRequest?> GetNextSignRequestInWorkflowAsync(
        Guid documentId,
        int currentOrder,
        CancellationToken cancellationToken = default)
    {
        SignRequest? result = await _dbSet
            .Include(sr => sr.Signer)
            .Where(sr => sr.DocumentId == documentId &&
                        sr.SignatureOrder > currentOrder &&
                        sr.Status == SignRequestStatus.Pending)
            .OrderBy(sr => sr.SignatureOrder)
            .FirstOrDefaultAsync(cancellationToken);
        return result;
    }
}