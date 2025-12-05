using DigitalSignature.Domain.Entities.Base;
using DigitalSignature.Domain.Enums;

namespace DigitalSignature.Domain.Entities;

public class Workflow : AuditableEntity
{
    public Guid DocumentId { get; set; }

    // Workflow Info
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Status
    public WorkflowStatus Status { get; set; } = WorkflowStatus.Draft;

    // Timing
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    // Configuration
    public bool IsSequential { get; set; } = true; // Ký tuần tự hay song song
    public bool RequireAllSignatures { get; set; } = true;

    // Progress
    public int TotalSteps { get; set; }
    public int CompletedSteps { get; set; } = 0;
    public int CurrentStepOrder { get; set; } = 1;

    // Navigation Properties
    public virtual Document Document { get; set; } = null!;
    public virtual ICollection<WorkflowStep> Steps { get; set; } = new List<WorkflowStep>();

    // Domain Methods
    public bool IsCompleted() => CompletedSteps >= TotalSteps;
    public bool CanProgress() => Status == WorkflowStatus.Active && !IsCompleted();
}