// ============================================
// 4. CreateDocumentHandler.cs
// ============================================
using DigitalSignature.Application.Common.Interfaces;
using DigitalSignature.Domain.Entities;
using DigitalSignature.Domain.Enums;
using DigitalSignature.Domain.Interfaces;
using DigitalSignature.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;

namespace DigitalSignature.Application.UseCases.Documents.Commands.CreateDocument;

public class CreateDocumentHandler : IRequestHandler<CreateDocumentCommand, CreateDocumentResponse>
{
    private readonly IDocumentRepository _documentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFileStorageService _fileStorageService;

    public CreateDocumentHandler(
        IDocumentRepository documentRepository,
        ICurrentUserService currentUserService,
        IFileStorageService fileStorageService)
    {
        _documentRepository = documentRepository;
        _currentUserService = currentUserService;
        _fileStorageService = fileStorageService;
    }

    public async Task<CreateDocumentResponse> Handle(
        CreateDocumentCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Upload file to storage (S3/Local)
        var fileName = $"{Guid.NewGuid()}_{request.File.FileName}";
        var filePath = await _fileStorageService.UploadAsync(request.File, fileName, cancellationToken);

        // 2. Calculate file hash
        var fileHash = await CalculateFileHashAsync(request.File);

        // 3. Create document entity
        var document = new Document
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            OriginalFileName = request.File.FileName,
            FilePath = filePath,
            ContentType = request.File.ContentType,
            FileSizeBytes = request.File.Length,
            FileHash = fileHash,
            FileHashAlgorithm = "SHA256",
            Title = request.Title,
            Description = request.Description,
            DocumentType = request.DocumentType,
            DocumentNumber = request.DocumentNumber,
            Status = DocumentStatus.Draft,
            UploadedByUserId = _currentUserService.UserId,
            UploadedAt = DateTime.UtcNow,
            ExpiresAt = request.ExpiresAt,
            RequiredSignatures = request.RequiredSignatures,
            CurrentSignatures = 0
        };

        // 4. Save to database
        await _documentRepository.AddAsync(document, cancellationToken);

        // 5. Return response
        return new CreateDocumentResponse
        {
            DocumentId = document.Id,
            FileName = document.OriginalFileName,
            FileHash = document.FileHash,
            FileSizeBytes = document.FileSizeBytes,
            Status = document.Status.ToString(),
            UploadedAt = document.UploadedAt
        };
    }

    private async Task<string> CalculateFileHashAsync(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var sha256 = SHA256.Create();
        var hashBytes = await sha256.ComputeHashAsync(stream);
        return Convert.ToBase64String(hashBytes);
    }
}