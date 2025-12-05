// ============================================
// 11. GetSignRequestHandler.cs
// ============================================
using MediatR;
using DigitalSignature.Domain.Interfaces.Repositories;

namespace DigitalSignature.Application.UseCases.Signatures.Queries.GetSignRequest;

public class GetSignRequestHandler : IRequestHandler<GetSignRequestQuery, GetSignRequestResponse>
{
    private readonly ISignRequestRepository _signRequestRepository;

    public GetSignRequestHandler(ISignRequestRepository signRequestRepository)
    {
        _signRequestRepository = signRequestRepository;
    }

    public async Task<GetSignRequestResponse> Handle(
        GetSignRequestQuery request,
        CancellationToken cancellationToken)
    {
        var signRequest = await _signRequestRepository.GetByIdWithDetailsAsync(
            request.SignRequestId,
            cancellationToken);

        if (signRequest == null)
            throw new KeyNotFoundException($"Sign request {request.SignRequestId} not found");

        return new GetSignRequestResponse
        {
            Id = signRequest.Id,
            DocumentId = signRequest.DocumentId,
            DocumentFileName = signRequest.Document.OriginalFileName,
            SignerUserEmail = signRequest.Signer.Email,
            ProviderName = signRequest.SignatureProvider.Name,
            Status = signRequest.Status.ToString(),
            SignatureOrder = signRequest.SignatureOrder,
            RequestedAt = signRequest.RequestedAt,
            SignedAt = signRequest.SignedAt,
            ExpiresAt = signRequest.ExpiresAt,
            IsExpired = signRequest.IsExpired(),
            SignatureReason = signRequest.SignatureReason
        };
    }
}