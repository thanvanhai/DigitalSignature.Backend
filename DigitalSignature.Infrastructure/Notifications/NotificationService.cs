// ============================================
// 3. NotificationService.cs (Basic Email)
// Path: Infrastructure/Notifications/NotificationService.cs
// Basic implementation - can be enhanced with SMTP/SendGrid later
// ============================================
using DigitalSignature.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace DigitalSignature.Infrastructure.Notifications;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(
        string toEmail,
        string subject,
        string body,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement actual email sending (SMTP, SendGrid, etc.)
        _logger.LogInformation(
            "Sending email to {Email} with subject: {Subject}",
            toEmail,
            subject);

        return Task.CompletedTask;
    }

    public Task SendSmsAsync(
        string phoneNumber,
        string message,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement SMS sending (Twilio, AWS SNS, etc.)
        _logger.LogInformation(
            "Sending SMS to {Phone}: {Message}",
            phoneNumber,
            message);

        return Task.CompletedTask;
    }

    public async Task SendOtpAsync(
        string email,
        string? phoneNumber,
        string otpCode,
        CancellationToken cancellationToken = default)
    {
        var message = $"Your OTP code is: {otpCode}. Valid for 5 minutes.";

        await SendEmailAsync(
            email,
            "Digital Signature - OTP Code",
            message,
            cancellationToken);

        if (!string.IsNullOrEmpty(phoneNumber))
        {
            await SendSmsAsync(phoneNumber, message, cancellationToken);
        }
    }

    public Task SendSignatureRequestAsync(
        string signerEmail,
        string documentName,
        string requestLink,
        CancellationToken cancellationToken = default)
    {
        var subject = "Document Signature Request";
        var body = $@"
            <h2>You have a new document to sign</h2>
            <p>Document: {documentName}</p>
            <p><a href='{requestLink}'>Click here to sign the document</a></p>
        ";

        return SendEmailAsync(signerEmail, subject, body, cancellationToken);
    }

    public Task SendSignatureCompletedAsync(
        string requesterEmail,
        string documentName,
        CancellationToken cancellationToken = default)
    {
        var subject = "Document Signed Successfully";
        var body = $@"
            <h2>Document has been signed</h2>
            <p>Document: {documentName}</p>
            <p>The document has been signed successfully.</p>
        ";

        return SendEmailAsync(requesterEmail, subject, body, cancellationToken);
    }
}