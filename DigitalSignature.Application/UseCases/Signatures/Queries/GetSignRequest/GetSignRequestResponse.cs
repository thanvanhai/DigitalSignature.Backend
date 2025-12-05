// ============================================
// 10. GetSignRequestResponse.cs
// ============================================
namespace DigitalSignature.Application.UseCases.Signatures.Queries.GetSignRequest;

public class GetSignRequestResponse
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public string DocumentFileName { get; set; } = string.Empty;
    public string SignerUserEmail { get; set; } = string.Empty;
    public string ProviderName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int SignatureOrder { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? SignedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsExpired { get; set; }
    public string? SignatureReason { get; set; }
}