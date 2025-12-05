namespace DigitalSignature.Application.DTOs.SignRequests
{
    public class VerifyOtpDto
    {
        public Guid SignRequestId { get; set; }
        public string Otp { get; set; }
    }
}
