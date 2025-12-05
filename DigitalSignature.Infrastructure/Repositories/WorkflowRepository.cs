// ============================================
// Infrastructure/Repositories/WorkflowRepository.cs
// ============================================
using Microsoft.EntityFrameworkCore;
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Infrastructure.Persistence;

namespace DigitalSignature.Infrastructure.Repositories;

public class WorkflowRepository : GenericRepository<Workflow>, IWorkflowRepository
{
    public WorkflowRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Workflow?> GetByIdWithStepsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(w => w.Document)
            .Include(w => w.Steps)
                .ThenInclude(s => s.AssignedToUser)
            .Include(w => w.Steps)
                .ThenInclude(s => s.SignRequests)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    public async Task<Workflow?> GetByDocumentIdAsync(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(w => w.Steps)
                .ThenInclude(s => s.AssignedToUser)
            .Include(w => w.Steps)
                .ThenInclude(s => s.SignRequests)
            .FirstOrDefaultAsync(w => w.DocumentId == documentId, cancellationToken);
    }

    public async Task<List<Workflow>> GetActiveWorkflowsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(w => w.Document)
            .Include(w => w.Steps)
            .Where(w => w.Status == WorkflowStatus.Active)
            .OrderByDescending(w => w.StartedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Workflow>> GetByStatusAsync(
        WorkflowStatus status,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(w => w.Document)
            .Include(w => w.Steps)
            .Where(w => w.Status == status)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<WorkflowStep?> GetCurrentStepAsync(
        Guid workflowId,
        CancellationToken cancellationToken = default)
    {
        var workflow = await _dbSet
            .Include(w => w.Steps)
                .ThenInclude(s => s.AssignedToUser)
            .FirstOrDefaultAsync(w => w.Id == workflowId, cancellationToken);

        if (workflow == null)
            return null;

        return workflow.Steps
            .FirstOrDefault(s => s.StepOrder == workflow.CurrentStepOrder);
    }

    public async Task<WorkflowStep?> GetNextStepAsync(
        Guid workflowId,
        CancellationToken cancellationToken = default)
    {
        var workflow = await _dbSet
            .Include(w => w.Steps)
                .ThenInclude(s => s.AssignedToUser)
            .FirstOrDefaultAsync(w => w.Id == workflowId, cancellationToken);

        if (workflow == null)
            return null;

        return workflow.Steps
            .FirstOrDefault(s => s.StepOrder == workflow.CurrentStepOrder + 1);
    }

    public async Task<List<WorkflowStep>> GetPendingStepsByUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.WorkflowSteps
            .Include(ws => ws.Workflow)
                .ThenInclude(w => w.Document)
            .Include(ws => ws.AssignedToUser)
            .Where(ws => ws.AssignedToUserId == userId &&
                        ws.Status == SignRequestStatus.Pending)
            .OrderBy(ws => ws.DueDate)
            .ToListAsync(cancellationToken);
    }
}