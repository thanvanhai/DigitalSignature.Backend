using DigitalSignature.Domain.Entities.Base;

namespace DigitalSignature.Domain.Entities;

public class Role : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? NormalizedName { get; set; }

    // Permissions (JSON string hoặc separate table)
    public string? Permissions { get; set; } // JSON: ["document:create", "document:sign", ...]

    // Navigation Properties
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}