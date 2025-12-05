namespace DigitalSignature.Domain.Models.Signature;

/// <summary>
/// Domain model for document signing request
/// </summary>
public class SignDocumentRequest
{
    public byte[] DocumentBytes { get; private set; }
    public string CertificateId { get; private set; }
    public string Pin { get; private set; }
    public string Reason { get; private set; }
    public string Location { get; private set; }
    public string ContactInfo { get; private set; }

    private SignDocumentRequest() { } // For EF Core

    public SignDocumentRequest(
        byte[] documentBytes,
        string certificateId,
        string pin,
        string reason,
        string location,
        string contactInfo)
    {
        DocumentBytes = documentBytes ?? throw new ArgumentNullException(nameof(documentBytes));
        CertificateId = certificateId ?? throw new ArgumentNullException(nameof(certificateId));
        Pin = pin ?? throw new ArgumentNullException(nameof(pin));
        Reason = reason ?? string.Empty;
        Location = location ?? string.Empty;
        ContactInfo = contactInfo ?? string.Empty;
    }
}