namespace DigitalSignature.Domain.Models.Signature;

/// <summary>
/// Information about a signature
/// </summary>
public class SignatureInfo
{
    public string SignerName { get; private set; } = string.Empty;
    public string SignerEmail { get; private set; } = string.Empty;
    public DateTime SignedAt { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public bool IsValid { get; private set; }

    public SignatureInfo(
        string signerName,
        string signerEmail,
        DateTime signedAt,
        string reason,
        string location,
        bool isValid)
    {
        SignerName = signerName;
        SignerEmail = signerEmail;
        SignedAt = signedAt;
        Reason = reason;
        Location = location;
        IsValid = isValid;
    }
}