// ============================================
// 3. CreateDocumentValidator.cs
// ============================================
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace DigitalSignature.Application.UseCases.Documents.Commands.CreateDocument;

public class CreateDocumentValidator : AbstractValidator<CreateDocumentCommand>
{
    private readonly string[] _allowedExtensions = { ".pdf", ".docx", ".xlsx" };
    private const long MaxFileSizeBytes = 50 * 1024 * 1024; // 50MB

    public CreateDocumentValidator()
    {
        RuleFor(x => x.File)
            .NotNull().WithMessage("File is required")
            .Must(BeValidFileSize).WithMessage($"File size must not exceed {MaxFileSizeBytes / 1024 / 1024}MB")
            .Must(BeValidFileExtension).WithMessage($"Only {string.Join(", ", _allowedExtensions)} files are allowed");

        RuleFor(x => x.RequiredSignatures)
            .GreaterThan(0).WithMessage("Required signatures must be at least 1")
            .LessThanOrEqualTo(10).WithMessage("Required signatures cannot exceed 10");

        RuleFor(x => x.ExpiresAt)
            .GreaterThan(DateTime.UtcNow).When(x => x.ExpiresAt.HasValue)
            .WithMessage("Expiry date must be in the future");
    }

    private bool BeValidFileSize(IFormFile file)
    {
        return file?.Length > 0 && file.Length <= MaxFileSizeBytes;
    }

    private bool BeValidFileExtension(IFormFile file)
    {
        if (file == null) return false;
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return _allowedExtensions.Contains(extension);
    }
}