namespace DigitalSignature.Domain.ValueObjects;

public record CertificateInfo
{
    public string SerialNumber { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public DateTime ValidFrom { get; init; }
    public DateTime ValidTo { get; init; }
    public string Thumbprint { get; init; } = string.Empty;

    public bool IsExpired() => DateTime.UtcNow > ValidTo;
    public bool IsValid() => DateTime.UtcNow >= ValidFrom && DateTime.UtcNow <= ValidTo;
}