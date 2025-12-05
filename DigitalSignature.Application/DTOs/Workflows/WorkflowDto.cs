namespace DigitalSignature.Application.DTOs.Workflows
{
    public class WorkflowDto
    {
        public Guid WorkflowId { get; set; }
        public string WorkflowName { get; set; }
        public Guid DocumentId { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<WorkflowStepDto> Steps { get; set; } = new();
    }
}
