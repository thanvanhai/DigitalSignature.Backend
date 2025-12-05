// ============================================
// 4. CreateSignRequestHandler.cs
// ============================================
using MediatR;
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Application.Common.Interfaces;

namespace DigitalSignature.Application.UseCases.Signatures.Commands.CreateSignRequest;

public class CreateSignRequestHandler : IRequestHandler<CreateSignRequestCommand, CreateSignRequestResponse>
{
    private readonly ISignRequestRepository _signRequestRepository;
    private readonly IDocumentRepository _documentRepository;
    private readonly ICurrentUserService _currentUserService;

    public CreateSignRequestHandler(
        ISignRequestRepository signRequestRepository,
        IDocumentRepository documentRepository,
        ICurrentUserService currentUserService)
    {
        _signRequestRepository = signRequestRepository;
        _documentRepository = documentRepository;
        _currentUserService = currentUserService;
    }

    public async Task<CreateSignRequestResponse> Handle(
        CreateSignRequestCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Validate document exists and can be signed
        var document = await _documentRepository.GetByIdAsync(request.DocumentId, cancellationToken);
        if (document == null)
            throw new KeyNotFoundException($"Document {request.DocumentId} not found");

        if (!document.CanBeSigned())
            throw new InvalidOperationException($"Document cannot be signed. Status: {document.Status}");

        // 2. Update document status if needed
        if (document.Status == DocumentStatus.Draft)
        {
            document.Status = DocumentStatus.PendingSignature;
            await _documentRepository.UpdateAsync(document, cancellationToken);
        }

        // 3. Create sign request
        var signRequest = new SignRequest
        {
            Id = Guid.NewGuid(),
            DocumentId = request.DocumentId,
            RequestedByUserId = _currentUserService.UserId,
            SignerUserId = request.SignerUserId,
            SignatureProviderId = request.SignatureProviderId,
            CertificateId = request.CertificateId,
            SignatureOrder = request.SignatureOrder,
            SignatureReason = request.SignatureReason,
            SignatureLocation = request.SignatureLocation,
            Status = SignRequestStatus.Pending,
            RequestedAt = DateTime.UtcNow,
            ExpiresAt = request.ExpiresAt ?? DateTime.UtcNow.AddDays(7) // Default 7 days
        };

        await _signRequestRepository.AddAsync(signRequest, cancellationToken);

        return new CreateSignRequestResponse
        {
            SignRequestId = signRequest.Id,
            DocumentId = signRequest.DocumentId,
            Status = signRequest.Status.ToString(),
            RequestedAt = signRequest.RequestedAt,
            ExpiresAt = signRequest.ExpiresAt
        };
    }
}
