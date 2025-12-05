// ============================================
// SignDocumentHandler.cs
// Path: Application/UseCases/Signatures/Commands/SignDocument/SignDocumentHandler.cs
// ============================================
using MediatR;
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.Interfaces;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Domain.Models.Signature;  
using DigitalSignature.Application.Common.Interfaces;
using System.Security.Cryptography;

namespace DigitalSignature.Application.UseCases.Signatures.Commands.SignDocument;

public class SignDocumentHandler : IRequestHandler<SignDocumentCommand, SignDocumentResponse>
{
    private readonly ISignRequestRepository _signRequestRepository;
    private readonly IDocumentRepository _documentRepository;
    private readonly ISignatureProviderFactory _providerFactory;
    private readonly IFileStorageService _fileStorageService;
    private readonly ICurrentUserService _currentUserService;

    public SignDocumentHandler(
        ISignRequestRepository signRequestRepository,
        IDocumentRepository documentRepository,
        ISignatureProviderFactory providerFactory,
        IFileStorageService fileStorageService,
        ICurrentUserService currentUserService)
    {
        _signRequestRepository = signRequestRepository;
        _documentRepository = documentRepository;
        _providerFactory = providerFactory;
        _fileStorageService = fileStorageService;
        _currentUserService = currentUserService;
    }

    public async Task<SignDocumentResponse> Handle(
        SignDocumentCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Get sign request with related data
        var signRequest = await _signRequestRepository.GetByIdWithDetailsAsync(
            request.SignRequestId,
            cancellationToken);

        if (signRequest == null)
            throw new KeyNotFoundException($"Sign request {request.SignRequestId} not found");

        // 2. Validate sign request
        ValidateSignRequest(signRequest);

        // 3. Validate OTP if provided
        if (!string.IsNullOrEmpty(request.OtpCode) &&
            !signRequest.IsOtpValid(request.OtpCode))
        {
            signRequest.OtpAttempts++;
            await _signRequestRepository.UpdateAsync(signRequest, cancellationToken);
            throw new UnauthorizedAccessException("Invalid or expired OTP code");
        }

        // 4. Get document file
        var documentBytes = await _fileStorageService.DownloadAsync(
            signRequest.Document.FilePath,
            cancellationToken);

        // 5. Get signature provider
        var provider = _providerFactory.GetProvider(signRequest.SignatureProvider.Code);

        // 6. Create domain model for signing request
        // ✅ ĐỔI TỪ SignRequest (Entity) → SignDocumentRequest (Domain Model)
        var signDocumentRequest = new SignDocumentRequest(
            documentBytes: documentBytes,
            certificateId: signRequest.CertificateId?.ToString() ?? string.Empty,
            pin: request.Pin ?? string.Empty,
            reason: signRequest.SignatureReason ?? "Document Signature",
            location: signRequest.SignatureLocation ?? "Vietnam",
            contactInfo: _currentUserService.Email ?? string.Empty
        );

        // 7. Sign document using provider
        var signResult = await provider.SignDocumentAsync(signDocumentRequest);

        if (!signResult.Success)
        {
            signRequest.Status = SignRequestStatus.Failed;
            await _signRequestRepository.UpdateAsync(signRequest, cancellationToken);
            throw new InvalidOperationException($"Signature failed: {signResult.ErrorMessage}");
        }

        // 8. Calculate signed document hash
        var signedHash = CalculateHash(signResult.SignedDocumentBytes);

        // 9. Update sign request entity
        signRequest.Status = SignRequestStatus.Completed;
        signRequest.SignedAt = DateTime.UtcNow;
        signRequest.SignatureValue = Convert.ToBase64String(signResult.SignatureBytes);
        signRequest.SignatureAlgorithm = signResult.Algorithm;
        signRequest.SignedDocumentHash = signedHash;
        signRequest.ProviderTransactionId = signResult.TransactionId;
        signRequest.ProviderResponseJson = signResult.RawResponse;

        await _signRequestRepository.UpdateAsync(signRequest, cancellationToken);

        // 10. Update document entity
        var document = signRequest.Document;
        document.CurrentSignatures++;

        if (document.IsFullySigned())
        {
            document.Status = DocumentStatus.FullySigned;
        }

        // 11. Save signed document to storage
        var signedFileName = $"signed_{document.FileName}";
        await _fileStorageService.UploadAsync(
            signResult.SignedDocumentBytes,
            signedFileName,
            cancellationToken);

        await _documentRepository.UpdateAsync(document, cancellationToken);

        // 12. Return response
        return new SignDocumentResponse
        {
            SignRequestId = signRequest.Id,
            DocumentId = document.Id,
            Status = signRequest.Status.ToString(),
            SignedAt = signRequest.SignedAt.Value,
            SignatureValue = signRequest.SignatureValue,
            SignedDocumentHash = signRequest.SignedDocumentHash
        };
    }

    private void ValidateSignRequest(SignRequest signRequest)
    {
        if (signRequest.SignerUserId != _currentUserService.UserId)
            throw new UnauthorizedAccessException("You are not authorized to sign this document");

        if (!signRequest.CanBeSigned())
            throw new InvalidOperationException($"Sign request cannot be processed. Status: {signRequest.Status}");

        if (signRequest.IsExpired())
            throw new InvalidOperationException("Sign request has expired");
    }

    private string CalculateHash(byte[] data)
    {
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(data);
        return Convert.ToBase64String(hashBytes);
    }
}