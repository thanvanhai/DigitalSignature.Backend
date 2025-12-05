// ============================================
// 5. GetDocumentByIdQuery.cs
// Path: Application/UseCases/Documents/Queries/GetDocumentById/
// ============================================
using MediatR;

namespace DigitalSignature.Application.UseCases.Documents.Queries.GetDocumentById;

public class GetDocumentByIdQuery : IRequest<GetDocumentByIdResponse>
{
    public Guid DocumentId { get; set; }
}