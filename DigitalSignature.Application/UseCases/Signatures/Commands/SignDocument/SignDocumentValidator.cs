// ============================================
// 7. SignDocumentValidator.cs
// ============================================
using FluentValidation;

namespace DigitalSignature.Application.UseCases.Signatures.Commands.SignDocument;

public class SignDocumentValidator : AbstractValidator<SignDocumentCommand>
{
    public SignDocumentValidator()
    {
        RuleFor(x => x.SignRequestId)
            .NotEmpty().WithMessage("Sign Request ID is required");

        // OTP or PIN required based on provider
        RuleFor(x => x)
            .Must(x => !string.IsNullOrEmpty(x.OtpCode) || !string.IsNullOrEmpty(x.Pin))
            .WithMessage("Either OTP code or PIN is required");
    }
}