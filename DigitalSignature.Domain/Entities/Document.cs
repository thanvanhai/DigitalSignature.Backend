using DigitalSignature.Domain.Entities.Base;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.ValueObjects;

namespace DigitalSignature.Domain.Entities;

public class Document : AuditableEntity
{
    // File Info
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty; // S3 key or local path
    public string ContentType { get; set; } = string.Empty; // application/pdf
    public long FileSizeBytes { get; set; }

    // Hash & Integrity
    public string FileHash { get; set; } = string.Empty; // SHA256
    public string? FileHashAlgorithm { get; set; } = "SHA256";

    // Document Metadata
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? DocumentType { get; set; } // Contract, Invoice, Report...
    public string? DocumentNumber { get; set; } // Số hợp đồng, số hóa đơn...

    // Status
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;

    // Upload Info
    public Guid UploadedByUserId { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Expiry
    public DateTime? ExpiresAt { get; set; }

    // Signature Info
    public int RequiredSignatures { get; set; } = 1;
    public int CurrentSignatures { get; set; } = 0;

    // Navigation Properties
    public virtual User UploadedBy { get; set; } = null!;
    public virtual ICollection<SignRequest> SignRequests { get; set; } = new List<SignRequest>();
    public virtual ICollection<Workflow> Workflows { get; set; } = new List<Workflow>();

    // Domain Methods
    public bool IsExpired() => ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
    public bool IsFullySigned() => CurrentSignatures >= RequiredSignatures;
    public bool CanBeSigned() => Status == DocumentStatus.PendingSignature && !IsExpired();
}