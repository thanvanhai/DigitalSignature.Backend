// ============================================
// 12. SendOtpCommand.cs
// Path: Application/UseCases/Signatures/Commands/SendOtp/
// ============================================
using MediatR;

namespace DigitalSignature.Application.UseCases.Signatures.Commands.SendOtp;

public class SendOtpCommand : IRequest<SendOtpResponse>
{
    public Guid SignRequestId { get; set; }
}