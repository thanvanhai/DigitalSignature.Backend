namespace DigitalSignature.Application.DTOs.Workflows
{
    public class CreateWorkflowDto
    {
        public Guid DocumentId { get; set; }
        public string WorkflowName { get; set; }
        public List<CreateWorkflowStepDto> Steps { get; set; } = new();
    }
}
