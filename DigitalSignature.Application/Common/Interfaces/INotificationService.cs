// ============================================
// 3. INotificationService.cs
// ============================================
namespace DigitalSignature.Application.Common.Interfaces;

public interface INotificationService
{
    Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
    Task SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
    Task SendOtpAsync(string email, string? phoneNumber, string otpCode, CancellationToken cancellationToken = default);
    Task SendSignatureRequestAsync(string signerEmail, string documentName, string requestLink, CancellationToken cancellationToken = default);
    Task SendSignatureCompletedAsync(string requesterEmail, string documentName, CancellationToken cancellationToken = default);
}