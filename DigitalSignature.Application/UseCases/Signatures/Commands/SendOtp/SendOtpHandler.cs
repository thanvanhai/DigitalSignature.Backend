// ============================================
// 14. SendOtpHandler.cs
// ============================================
using MediatR;
using DigitalSignature.Domain.Interfaces.Repositories;
using DigitalSignature.Application.Common.Interfaces;

namespace DigitalSignature.Application.UseCases.Signatures.Commands.SendOtp;

public class SendOtpHandler : IRequestHandler<SendOtpCommand, SendOtpResponse>
{
    private readonly ISignRequestRepository _signRequestRepository;
    private readonly INotificationService _notificationService;

    public SendOtpHandler(
        ISignRequestRepository signRequestRepository,
        INotificationService notificationService)
    {
        _signRequestRepository = signRequestRepository;
        _notificationService = notificationService;
    }

    public async Task<SendOtpResponse> Handle(
        SendOtpCommand request,
        CancellationToken cancellationToken)
    {
        var signRequest = await _signRequestRepository.GetByIdWithDetailsAsync(
            request.SignRequestId,
            cancellationToken);

        if (signRequest == null)
            throw new KeyNotFoundException($"Sign request {request.SignRequestId} not found");

        // Generate OTP (6 digits)
        var otp = new Random().Next(100000, 999999).ToString();

        signRequest.OtpCode = otp;
        signRequest.OtpSentAt = DateTime.UtcNow;
        signRequest.OtpExpiresAt = DateTime.UtcNow.AddMinutes(5); // 5 minutes expiry
        signRequest.OtpAttempts = 0;

        await _signRequestRepository.UpdateAsync(signRequest, cancellationToken);

        // Send OTP via email/SMS
        await _notificationService.SendOtpAsync(
            signRequest.Signer.Email,
            signRequest.Signer.PhoneNumber,
            otp,
            cancellationToken);

        return new SendOtpResponse
        {
            Success = true,
            Message = "OTP sent successfully",
            ExpiresAt = signRequest.OtpExpiresAt.Value
        };
    }
}