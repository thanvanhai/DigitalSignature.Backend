// ============================================
// 10. GetUserDocumentsHandler.cs
// ============================================
using DigitalSignature.Application.Common.Interfaces;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.Interfaces;
using DigitalSignature.Domain.Interfaces.Repositories;
using MediatR;

namespace DigitalSignature.Application.UseCases.Documents.Queries.GetUserDocuments;

public class GetUserDocumentsHandler : IRequestHandler<GetUserDocumentsQuery, GetUserDocumentsResponse>
{
    private readonly IDocumentRepository _documentRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetUserDocumentsHandler(
        IDocumentRepository documentRepository,
        ICurrentUserService currentUserService)
    {
        _documentRepository = documentRepository;
        _currentUserService = currentUserService;
    }

    public async Task<GetUserDocumentsResponse> Handle(
        GetUserDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        // Apply filters
        DocumentStatus? status = null;
        if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<DocumentStatus>(request.Status, out var parsedStatus))
        {
            status = parsedStatus;
        }

        var (documents, totalCount) = await _documentRepository.GetUserDocumentsAsync(
            userId,
            request.PageNumber,
            request.PageSize,
            status,
            request.DocumentType,
            cancellationToken);

        var documentDtos = documents.Select(d => new DocumentDto
        {
            Id = d.Id,
            OriginalFileName = d.OriginalFileName,
            Title = d.Title,
            Status = d.Status.ToString(),
            UploadedAt = d.UploadedAt,
            CurrentSignatures = d.CurrentSignatures,
            RequiredSignatures = d.RequiredSignatures
        }).ToList();

        return new GetUserDocumentsResponse
        {
            Documents = documentDtos,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}