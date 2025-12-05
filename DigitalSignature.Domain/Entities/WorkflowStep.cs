using DigitalSignature.Domain.Entities.Base;
using DigitalSignature.Domain.Enums;

namespace DigitalSignature.Domain.Entities;

public class WorkflowStep : AuditableEntity
{
    public Guid WorkflowId { get; set; }

    // Step Info
    public int StepOrder { get; set; }
    public string StepName { get; set; } = string.Empty;
    public string? StepDescription { get; set; }

    // Assignee
    public Guid AssignedToUserId { get; set; }
    public Guid? AssignedRoleId { get; set; } // Hoặc assign theo role

    // Status
    public SignRequestStatus Status { get; set; } = SignRequestStatus.Pending;

    // Timing
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? DueDate { get; set; }

    // Actions
    public bool RequiresSignature { get; set; } = true;
    public bool RequiresApproval { get; set; } = false;

    // Result
    public string? ActionTaken { get; set; } // "Signed", "Approved", "Rejected"
    public string? Comments { get; set; }

    // Navigation Properties
    public virtual Workflow Workflow { get; set; } = null!;
    public virtual User AssignedToUser { get; set; } = null!;
    public virtual Role? AssignedRole { get; set; }
    public virtual ICollection<SignRequest> SignRequests { get; set; } = new List<SignRequest>();

    // Domain Methods
    public bool IsOverdue() => DueDate.HasValue && DateTime.UtcNow > DueDate.Value && Status == SignRequestStatus.Pending;
}