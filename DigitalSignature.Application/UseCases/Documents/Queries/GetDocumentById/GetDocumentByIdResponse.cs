// ============================================
// 6. GetDocumentByIdResponse.cs
// ============================================
namespace DigitalSignature.Application.UseCases.Documents.Queries.GetDocumentById;

public class GetDocumentByIdResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileHash { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? DocumentType { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int RequiredSignatures { get; set; }
    public int CurrentSignatures { get; set; }
    public bool IsExpired { get; set; }
    public bool IsFullySigned { get; set; }
}