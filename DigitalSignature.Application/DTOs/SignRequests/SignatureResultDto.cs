namespace DigitalSignature.Application.DTOs.SignRequests
{
    public class SignatureResultDto
    {
        public string SignatureValue { get; set; }
        public DateTime SignedAt { get; set; }
    }
}
