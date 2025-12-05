namespace DigitalSignature.Application.DTOs.Workflows
{
    public class WorkflowStepDto
    {
        public Guid StepId { get; set; }
        public int Order { get; set; }
        public Guid UserId { get; set; }
        public string ActionType { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
