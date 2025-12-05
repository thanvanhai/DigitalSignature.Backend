using DigitalSignature.Domain.Interfaces;
using DigitalSignature.Domain.Models.Signature;

namespace DigitalSignature.Infrastructure.SignatureProviders;

public class MisaSignProvider : ISignatureProvider
{
    public string ProviderCode => "MISA";
    public string ProviderName => "MISA eContract";

    public async Task<SignResult> SignDocumentAsync(SignDocumentRequest request)
    {
        // Implementation
        await Task.Delay(100);
        return SignResult.SuccessResult(
            signedDocumentBytes: request.DocumentBytes,
            signatureBytes: new byte[] { 0x01, 0x02 },
            algorithm: "SHA256withRSA",
            transactionId: Guid.NewGuid().ToString()
        );
    }

    public async Task<ValidateResult> ValidateSignatureAsync(byte[] documentBytes)
    {
        // Implementation
        await Task.Delay(50);
        return ValidateResult.Valid(new List<SignatureInfo>());
    }

    public async Task<CertificateInfo> GetCertificateInfoAsync(string certificateId)
    {
        // Implementation
        await Task.Delay(50);
        return new CertificateInfo(
            certificateId: certificateId,
            subjectDN: "CN=Test User",
            issuerDN: "CN=MISA CA",
            validFrom: DateTime.UtcNow.AddYears(-1),
            validTo: DateTime.UtcNow.AddYears(1),
            serialNumber: "123456789"
        );
    }

    public async Task<bool> VerifyOtpAsync(string transactionId, string otpCode)
    {
        await Task.Delay(50);
        return otpCode == "123456";
    }
}