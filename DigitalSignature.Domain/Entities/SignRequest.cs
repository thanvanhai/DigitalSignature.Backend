using DigitalSignature.Domain.Entities.Base;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.ValueObjects;

namespace DigitalSignature.Domain.Entities;

public class SignRequest : AuditableEntity
{
    // References
    public Guid DocumentId { get; set; }
    public Guid RequestedByUserId { get; set; } // Người yêu cầu ký
    public Guid SignerUserId { get; set; } // Người ký
    public Guid? CertificateId { get; set; }
    public Guid SignatureProviderId { get; set; }
    public Guid? WorkflowStepId { get; set; }

    // Request Info
    public int SignatureOrder { get; set; } = 1; // Thứ tự ký (1, 2, 3...)
    public string? SignatureReason { get; set; } // Lý do ký
    public string? SignatureLocation { get; set; } // Địa điểm ký

    // Status
    public SignRequestStatus Status { get; set; } = SignRequestStatus.Pending;

    // Timing
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SignedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    // Signature Data
    public string? SignatureValue { get; set; } // Base64 signature
    public string? SignatureAlgorithm { get; set; }
    public string? SignedDocumentHash { get; set; }

    // OTP (if used)
    public string? OtpCode { get; set; }
    public DateTime? OtpSentAt { get; set; }
    public DateTime? OtpExpiresAt { get; set; }
    public int OtpAttempts { get; set; } = 0;

    // Provider Response
    public string? ProviderTransactionId { get; set; }
    public string? ProviderResponseJson { get; set; }

    // Rejection
    public string? RejectionReason { get; set; }
    public DateTime? RejectedAt { get; set; }

    // Navigation Properties
    public virtual Document Document { get; set; } = null!;
    public virtual User RequestedBy { get; set; } = null!;
    public virtual User Signer { get; set; } = null!;
    public virtual UserCertificate? Certificate { get; set; }
    public virtual SignatureProvider SignatureProvider { get; set; } = null!;
    public virtual WorkflowStep? WorkflowStep { get; set; }

    // Domain Methods
    public bool IsExpired() => ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
    public bool CanBeSigned() => Status == SignRequestStatus.Pending && !IsExpired();
    public bool IsOtpValid(string otp) => OtpCode == otp && OtpExpiresAt > DateTime.UtcNow;
}