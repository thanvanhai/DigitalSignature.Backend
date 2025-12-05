// ============================================
// Domain/Interfaces/Repositories/IWorkflowRepository.cs
// ============================================
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;

namespace DigitalSignature.Domain.Interfaces.Repositories;

public interface IWorkflowRepository : IGenericRepository<Workflow>
{
    /// <summary>
    /// Lấy workflow kèm steps và related data
    /// </summary>
    Task<Workflow?> GetByIdWithStepsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy workflow của document
    /// </summary>
    Task<Workflow?> GetByDocumentIdAsync(
        Guid documentId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy danh sách active workflows
    /// </summary>
    Task<List<Workflow>> GetActiveWorkflowsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy workflows theo status
    /// </summary>
    Task<List<Workflow>> GetByStatusAsync(
        WorkflowStatus status,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy step hiện tại của workflow
    /// </summary>
    Task<WorkflowStep?> GetCurrentStepAsync(
        Guid workflowId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy step tiếp theo của workflow
    /// </summary>
    Task<WorkflowStep?> GetNextStepAsync(
        Guid workflowId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lấy các pending steps của user
    /// </summary>
    Task<List<WorkflowStep>> GetPendingStepsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}