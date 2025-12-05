using DigitalSignature.Domain.Entities.Base;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.ValueObjects;

namespace DigitalSignature.Domain.Entities;

public class UserCertificate : AuditableEntity
{
    public Guid UserId { get; set; }

    // Certificate Info
    public string CertificateName { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public string Thumbprint { get; set; } = string.Empty;

    // Certificate Data (stored as Base64 or file path)
    public string? CertificateData { get; set; }
    public string? PublicKey { get; set; }

    // Status
    public CertificateStatus Status { get; set; } = CertificateStatus.Active;
    public bool IsDefault { get; set; } = false;

    // Metadata
    public string? KeyUsage { get; set; } // JSON array
    public string? ExtendedKeyUsage { get; set; }

    // Navigation Properties
    public virtual User User { get; set; } = null!;
    public virtual ICollection<SignRequest> SignRequests { get; set; } = new List<SignRequest>();

    // Domain Methods
    public bool IsExpired() => DateTime.UtcNow > ValidTo;
    public bool IsValid() => Status == CertificateStatus.Active && !IsExpired();
}