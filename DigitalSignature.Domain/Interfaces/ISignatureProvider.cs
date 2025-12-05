using DigitalSignature.Domain.Models.Signature;

namespace DigitalSignature.Domain.Interfaces;

/// <summary>
/// Interface cho các signature providers
/// </summary>
public interface ISignatureProvider
{
    string ProviderCode { get; }
    string ProviderName { get; }

    Task<SignResult> SignDocumentAsync(SignDocumentRequest request);
    Task<ValidateResult> ValidateSignatureAsync(byte[] documentBytes);
    Task<CertificateInfo> GetCertificateInfoAsync(string certificateId);
    Task<bool> VerifyOtpAsync(string transactionId, string otpCode);
}