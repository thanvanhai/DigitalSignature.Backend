namespace DigitalSignature.Domain.Models.Signature;

/// <summary>
/// Certificate information
/// </summary>
public class CertificateInfo
{
    public string CertificateId { get; private set; } = string.Empty;
    public string SubjectDN { get; private set; } = string.Empty;
    public string IssuerDN { get; private set; } = string.Empty;
    public DateTime ValidFrom { get; private set; }
    public DateTime ValidTo { get; private set; }
    public string SerialNumber { get; private set; } = string.Empty;

    public bool IsExpired => DateTime.UtcNow > ValidTo;
    public bool IsNotYetValid => DateTime.UtcNow < ValidFrom;
    public bool IsValid => !IsExpired && !IsNotYetValid;

    public CertificateInfo(
        string certificateId,
        string subjectDN,
        string issuerDN,
        DateTime validFrom,
        DateTime validTo,
        string serialNumber)
    {
        CertificateId = certificateId;
        SubjectDN = subjectDN;
        IssuerDN = issuerDN;
        ValidFrom = validFrom;
        ValidTo = validTo;
        SerialNumber = serialNumber;
    }
}