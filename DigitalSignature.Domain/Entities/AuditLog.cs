using DigitalSignature.Domain.Entities.Base;
using DigitalSignature.Domain.Enums;

namespace DigitalSignature.Domain.Entities;

public class AuditLog : BaseEntity
{
    // Who
    public Guid? UserId { get; set; }
    public string? Username { get; set; }
    public string? UserEmail { get; set; }

    // What
    public AuditAction Action { get; set; }
    public string EntityName { get; set; } = string.Empty; // "Document", "SignRequest"
    public Guid? EntityId { get; set; }

    // When
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Where
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }

    // Details
    public string? OldValues { get; set; } // JSON
    public string? NewValues { get; set; } // JSON
    public string? Description { get; set; }

    // Result
    public bool IsSuccess { get; set; } = true;
    public string? ErrorMessage { get; set; }

    // Navigation Properties
    public virtual User? User { get; set; }
}