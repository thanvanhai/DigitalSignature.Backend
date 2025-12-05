namespace DigitalSignature.Domain.Models.Signature;

/// <summary>
/// Result of signature validation
/// </summary>
public class ValidateResult
{
    public bool IsValid { get; private set; }
    public List<SignatureInfo> Signatures { get; private set; } = new();
    public string? ErrorMessage { get; private set; }

    private ValidateResult() { }

    public static ValidateResult Valid(List<SignatureInfo> signatures)
    {
        return new ValidateResult
        {
            IsValid = true,
            Signatures = signatures
        };
    }

    public static ValidateResult Invalid(string errorMessage)
    {
        return new ValidateResult
        {
            IsValid = false,
            ErrorMessage = errorMessage
        };
    }
}