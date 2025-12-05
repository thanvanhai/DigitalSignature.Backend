// ============================================
// 2. DocumentRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalSignature.Infrastructure.Repositories;

public class DocumentRepository : GenericRepository<Document>, IDocumentRepository
{
    public DocumentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Document?> GetByIdWithSignRequestsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.SignRequests)
                .ThenInclude(sr => sr.Signer)
            .Include(d => d.SignRequests)
                .ThenInclude(sr => sr.SignatureProvider)
            .Include(d => d.UploadedBy)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<Document?> GetByIdWithAllDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.SignRequests)
                .ThenInclude(sr => sr.Signer)
            .Include(d => d.SignRequests)
                .ThenInclude(sr => sr.SignatureProvider)
            .Include(d => d.SignRequests)
                .ThenInclude(sr => sr.Certificate)
            .Include(d => d.Workflows)
                .ThenInclude(w => w.Steps)
            .Include(d => d.UploadedBy)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<(List<Document> Documents, int TotalCount)> GetUserDocumentsAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        DocumentStatus? status = null,
        string? documentType = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(d => d.UploadedBy)
            .Where(d => d.UploadedByUserId == userId);

        if (status.HasValue)
        {
            query = query.Where(d => d.Status == status.Value);
        }

        if (!string.IsNullOrEmpty(documentType))
        {
            query = query.Where(d => d.DocumentType == documentType);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var documents = await query
            .OrderByDescending(d => d.UploadedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (documents, totalCount);
    }

    public async Task<List<Document>> GetPendingDocumentsForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(d => d.SignRequests)
            .Where(d => d.Status == DocumentStatus.PendingSignature &&
                       d.SignRequests.Any(sr => sr.SignerUserId == userId &&
                                              sr.Status == SignRequestStatus.Pending))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Document>> GetExpiredDocumentsAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Where(d => d.ExpiresAt.HasValue && d.ExpiresAt.Value < now &&
                       d.Status != DocumentStatus.Expired)
            .ToListAsync(cancellationToken);
    }

    public async Task<Document?> GetByFileHashAsync(
        string fileHash,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(d => d.FileHash == fileHash, cancellationToken);
    }
}