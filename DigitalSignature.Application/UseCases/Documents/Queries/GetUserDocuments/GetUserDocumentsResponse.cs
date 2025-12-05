// ============================================
// 9. GetUserDocumentsResponse.cs
// ============================================
namespace DigitalSignature.Application.UseCases.Documents.Queries.GetUserDocuments;

public class GetUserDocumentsResponse
{
    public List<DocumentDto> Documents { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class DocumentDto
{
    public Guid Id { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public int CurrentSignatures { get; set; }
    public int RequiredSignatures { get; set; }
}