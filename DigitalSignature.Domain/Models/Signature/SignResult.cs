namespace DigitalSignature.Domain.Models.Signature;

/// <summary>
/// Result after signing operation
/// </summary>
public class SignResult
{
    public bool Success { get; private set; }
    public byte[] SignedDocumentBytes { get; private set; }
    public byte[] SignatureBytes { get; private set; }
    public string Algorithm { get; private set; }
    public string? TransactionId { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string? RawResponse { get; private set; }

    private SignResult() { } // For serialization

    public static SignResult SuccessResult(
        byte[] signedDocumentBytes,
        byte[] signatureBytes,
        string algorithm,
        string? transactionId = null,
        string? rawResponse = null)
    {
        return new SignResult
        {
            Success = true,
            SignedDocumentBytes = signedDocumentBytes,
            SignatureBytes = signatureBytes,
            Algorithm = algorithm,
            TransactionId = transactionId,
            RawResponse = rawResponse
        };
    }

    public static SignResult FailureResult(string errorMessage, string? rawResponse = null)
    {
        return new SignResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            RawResponse = rawResponse,
            SignedDocumentBytes = Array.Empty<byte>(),
            SignatureBytes = Array.Empty<byte>(),
            Algorithm = string.Empty
        };
    }
}