// ============================================
// 2. IDocumentRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;

namespace DigitalSignature.Domain.Interfaces.Repositories;

public interface IDocumentRepository : IGenericRepository<Document>
{
    /// <summary>
    /// Lấy document kèm SignRequests
    /// </summary>
    Task<Document?> GetByIdWithSignRequestsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy document kèm tất cả related data (SignRequests, Workflows, User)
    /// </summary>
    Task<Document?> GetByIdWithAllDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy danh sách documents của user với pagination và filter
    /// </summary>
    Task<(List<Document> Documents, int TotalCount)> GetUserDocumentsAsync(
        Guid userId,
        int pageNumber,
        int pageSize,
        DocumentStatus? status = null,
        string? documentType = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy documents đang chờ ký cho user
    /// </summary>
    Task<List<Document>> GetPendingDocumentsForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy documents đã hết hạn
    /// </summary>
    Task<List<Document>> GetExpiredDocumentsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tìm document theo hash
    /// </summary>
    Task<Document?> GetByFileHashAsync(
        string fileHash,
        CancellationToken cancellationToken = default);
}