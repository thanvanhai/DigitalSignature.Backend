namespace DigitalSignature.Application.DTOs.SignRequests
{
    public class CreateSignRequestDto
    {
        public Guid DocumentId { get; set; }
        public Guid CertificateId { get; set; }
        public Guid ProviderId { get; set; }
        public string HashAlgorithm { get; set; } = "SHA256";
    }
}
