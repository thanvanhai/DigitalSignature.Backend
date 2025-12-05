// ============================================
// 1. CreateSignRequestCommand.cs
// Path: Application/UseCases/Signatures/Commands/CreateSignRequest/
// ============================================
using MediatR;

namespace DigitalSignature.Application.UseCases.Signatures.Commands.CreateSignRequest;

public class CreateSignRequestCommand : IRequest<CreateSignRequestResponse>
{
    public Guid DocumentId { get; set; }
    public Guid SignerUserId { get; set; }
    public Guid SignatureProviderId { get; set; }
    public Guid? CertificateId { get; set; }
    public int SignatureOrder { get; set; } = 1;
    public string? SignatureReason { get; set; }
    public string? SignatureLocation { get; set; }
    public DateTime? ExpiresAt { get; set; }
}