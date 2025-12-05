// ============================================
// 13. SendOtpResponse.cs
// ============================================
namespace DigitalSignature.Application.UseCases.Signatures.Commands.SendOtp;

public class SendOtpResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}