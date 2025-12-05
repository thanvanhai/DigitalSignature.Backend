namespace DigitalSignature.Domain.Entities.Base;

public abstract class AuditableEntity : BaseEntity
{
    public Guid? CreatedBy { get; set; }
    public Guid? ModifiedBy { get; set; }
    public string? CreatedByName { get; set; }
    public string? ModifiedByName { get; set; }
}