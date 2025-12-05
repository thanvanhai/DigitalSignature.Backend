namespace DigitalSignature.Application.DTOs.Documents
{
    public class DocumentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public long FileSize { get; set; }
        public string Description { get; set; }
        public DateTime UploadedAt { get; set; }
        public Guid UploadedBy { get; set; }
    }
}
