// ============================================
// 6. SignDocumentResponse.cs
// ============================================
namespace DigitalSignature.Application.UseCases.Signatures.Commands.SignDocument;

public class SignDocumentResponse
{
    public Guid SignRequestId { get; set; }
    public Guid DocumentId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime SignedAt { get; set; }
    public string SignatureValue { get; set; } = string.Empty;
    public string SignedDocumentHash { get; set; } = string.Empty;
}