namespace DigitalSignature.Domain.Enums;

public enum CertificateStatus
{
    Active = 0,
    Expired = 1,
    Revoked = 2,
    Suspended = 3,
    PendingActivation = 4
}