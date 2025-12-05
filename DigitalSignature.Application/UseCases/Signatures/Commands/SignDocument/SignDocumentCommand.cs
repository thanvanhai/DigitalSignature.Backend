// ============================================
// 5. SignDocumentCommand.cs
// Path: Application/UseCases/Signatures/Commands/SignDocument/
// ============================================
using MediatR;

namespace DigitalSignature.Application.UseCases.Signatures.Commands.SignDocument;

public class SignDocumentCommand : IRequest<SignDocumentResponse>
{
    public Guid SignRequestId { get; set; }
    public string? OtpCode { get; set; }
    public string? Pin { get; set; }
    public string? CertificatePassword { get; set; }
}