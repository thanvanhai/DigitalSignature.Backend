// ============================================
// 3. CreateSignRequestValidator.cs
// ============================================
using FluentValidation;

namespace DigitalSignature.Application.UseCases.Signatures.Commands.CreateSignRequest;

public class CreateSignRequestValidator : AbstractValidator<CreateSignRequestCommand>
{
    public CreateSignRequestValidator()
    {
        RuleFor(x => x.DocumentId)
            .NotEmpty().WithMessage("Document ID is required");

        RuleFor(x => x.SignerUserId)
            .NotEmpty().WithMessage("Signer User ID is required");

        RuleFor(x => x.SignatureProviderId)
            .NotEmpty().WithMessage("Signature Provider is required");

        RuleFor(x => x.SignatureOrder)
            .GreaterThan(0).WithMessage("Signature order must be greater than 0");

        RuleFor(x => x.ExpiresAt)
            .GreaterThan(DateTime.UtcNow).When(x => x.ExpiresAt.HasValue)
            .WithMessage("Expiry date must be in the future");
    }
}
