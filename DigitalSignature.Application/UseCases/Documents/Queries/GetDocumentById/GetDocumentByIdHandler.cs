// ============================================
// 7. GetDocumentByIdHandler.cs
// ============================================
using MediatR;
using DigitalSignature.Domain.Interfaces.Repositories;

namespace DigitalSignature.Application.UseCases.Documents.Queries.GetDocumentById;

public class GetDocumentByIdHandler : IRequestHandler<GetDocumentByIdQuery, GetDocumentByIdResponse>
{
    private readonly IDocumentRepository _documentRepository;

    public GetDocumentByIdHandler(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<GetDocumentByIdResponse> Handle(
        GetDocumentByIdQuery request,
        CancellationToken cancellationToken)
    {
        var document = await _documentRepository.GetByIdAsync(request.DocumentId, cancellationToken);

        if (document == null)
        {
            throw new KeyNotFoundException($"Document with ID {request.DocumentId} not found");
        }

        return new GetDocumentByIdResponse
        {
            Id = document.Id,
            FileName = document.FileName,
            OriginalFileName = document.OriginalFileName,
            ContentType = document.ContentType,
            FileSizeBytes = document.FileSizeBytes,
            FileHash = document.FileHash,
            Title = document.Title,
            Description = document.Description,
            DocumentType = document.DocumentType,
            Status = document.Status.ToString(),
            UploadedAt = document.UploadedAt,
            ExpiresAt = document.ExpiresAt,
            RequiredSignatures = document.RequiredSignatures,
            CurrentSignatures = document.CurrentSignatures,
            IsExpired = document.IsExpired(),
            IsFullySigned = document.IsFullySigned()
        };
    }
}
