// ============================================
// 3. ISignRequestRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;

namespace DigitalSignature.Domain.Interfaces.Repositories;

public interface ISignRequestRepository : IGenericRepository<SignRequest>
{
    /// <summary>
    /// Lấy sign request kèm tất cả related data (Document, Users, Provider, Certificate)
    /// </summary>
    Task<SignRequest?> GetByIdWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy danh sách sign requests đang chờ cho user
    /// </summary>
    Task<List<SignRequest>> GetPendingSignRequestsForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy tất cả sign requests của một document
    /// </summary>
    Task<List<SignRequest>> GetSignRequestsByDocumentAsync(
        Guid documentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy sign request theo workflow step
    /// </summary>
    Task<SignRequest?> GetByWorkflowStepAsync(
        Guid workflowStepId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy sign requests đã hết hạn
    /// </summary>
    Task<List<SignRequest>> GetExpiredSignRequestsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Kiểm tra user có quyền ký document không
    /// </summary>
    Task<bool> CanUserSignDocumentAsync(
        Guid userId,
        Guid documentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy sign request tiếp theo trong workflow
    /// </summary>
    Task<SignRequest?> GetNextSignRequestInWorkflowAsync(
        Guid documentId,
        int currentOrder,
        CancellationToken cancellationToken = default);
}
