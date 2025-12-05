// ============================================
// 2. CreateDocumentResponse.cs
// ============================================
namespace DigitalSignature.Application.UseCases.Documents.Commands.CreateDocument;

public class CreateDocumentResponse
{
    public Guid DocumentId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileHash { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
}