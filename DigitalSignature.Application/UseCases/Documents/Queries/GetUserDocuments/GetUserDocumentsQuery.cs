// ============================================
// 8. GetUserDocumentsQuery.cs
// Path: Application/UseCases/Documents/Queries/GetUserDocuments/
// ============================================
using MediatR;

namespace DigitalSignature.Application.UseCases.Documents.Queries.GetUserDocuments;

public class GetUserDocumentsQuery : IRequest<GetUserDocumentsResponse>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Status { get; set; }
    public string? DocumentType { get; set; }
}