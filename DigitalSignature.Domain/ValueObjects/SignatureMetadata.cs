namespace DigitalSignature.Domain.ValueObjects;

public record SignatureMetadata
{
    public string SignatureValue { get; init; } = string.Empty;
    public string SignatureAlgorithm { get; init; } = string.Empty;
    public DateTime SignedAt { get; init; }
    public string SignerName { get; init; } = string.Empty;
    public string SignerEmail { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
}