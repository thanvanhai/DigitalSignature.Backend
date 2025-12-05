using DigitalSignature.Domain.Entities.Base;

namespace DigitalSignature.Domain.Entities;

public class User : AuditableEntity
{
    // Basic Info
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }

    // Status
    public bool IsActive { get; set; } = true;
    public bool EmailConfirmed { get; set; } = false;
    public bool PhoneNumberConfirmed { get; set; } = false;

    // Security
    public DateTime? LastLoginAt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public int AccessFailedCount { get; set; } = 0;
    public bool LockoutEnabled { get; set; } = true;
    public DateTime? LockoutEnd { get; set; }

    // Navigation Properties
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public virtual ICollection<UserCertificate> Certificates { get; set; } = new List<UserCertificate>();
    public virtual ICollection<Document> UploadedDocuments { get; set; } = new List<Document>();
    public virtual ICollection<SignRequest> SignRequests { get; set; } = new List<SignRequest>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}