namespace DigitalSignature.Application.DTOs.Workflows
{
    public class CreateWorkflowStepDto
    {
        public int Order { get; set; }          // Thứ tự bước
        public Guid UserId { get; set; }        // Người được giao ký
        public string ActionType { get; set; }  // Loại hành động: "SIGN", "APPROVE"
    }
}
