using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Workflows.Domain.Entities;

public class WorkflowExecutionLog : BaseEntity
{
    public Guid ExecutionId { get; set; }
    public WorkflowExecution Execution { get; set; } = null!;
    public Guid? NodeId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
