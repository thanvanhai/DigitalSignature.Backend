using DigitalSignature.Domain.Entities.Base;
using DigitalSignature.Domain.Enums;

namespace DigitalSignature.Domain.Entities;

public class SignatureProvider : AuditableEntity
{
    public string Name { get; set; } = string.Empty; // "MISA CA", "VNPT CA"
    public string Code { get; set; } = string.Empty; // "MISA", "VNPT"
    public ProviderType Type { get; set; }

    // API Configuration
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string? ApiKey { get; set; }
    public string? ApiSecret { get; set; }
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }

    // Configuration (JSON)
    public string? ConfigurationJson { get; set; }

    // Status
    public bool IsActive { get; set; } = true;
    public bool IsDefault { get; set; } = false;

    // Capabilities
    public bool SupportsRemoteSigning { get; set; } = true;
    public bool SupportsLocalSigning { get; set; } = false;
    public bool SupportsTimestamp { get; set; } = true;
    public bool SupportsOtp { get; set; } = true;

    // Metadata
    public string? Description { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPhone { get; set; }
    public string? WebsiteUrl { get; set; }

    // Navigation Properties
    public virtual ICollection<SignRequest> SignRequests { get; set; } = new List<SignRequest>();
}