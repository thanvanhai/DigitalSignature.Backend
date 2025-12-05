namespace DigitalSignature.Application.DTOs.Certificates
{
    public class CertificateDto
    {
        public Guid Id { get; set; }
        public string Serial { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string Issuer { get; set; }
        public string Subject { get; set; }
        public bool IsDefault { get; set; }
    }
}
