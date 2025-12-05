namespace DigitalSignature.Domain.ValueObjects;

public record HashInfo
{
    public string Algorithm { get; init; } = "SHA256";
    public string Value { get; init; } = string.Empty;

    public HashInfo() { }

    public HashInfo(string algorithm, string value)
    {
        if (string.IsNullOrWhiteSpace(algorithm))
            throw new ArgumentException("Algorithm cannot be empty", nameof(algorithm));

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Hash value cannot be empty", nameof(value));

        Algorithm = algorithm;
        Value = value;
    }
}