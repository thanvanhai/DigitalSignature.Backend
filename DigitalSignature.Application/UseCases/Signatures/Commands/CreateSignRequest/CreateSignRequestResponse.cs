// ============================================
// 2. CreateSignRequestResponse.cs
// ============================================
namespace DigitalSignature.Application.UseCases.Signatures.Commands.CreateSignRequest;

public class CreateSignRequestResponse
{
    public Guid SignRequestId { get; set; }
    public Guid DocumentId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}