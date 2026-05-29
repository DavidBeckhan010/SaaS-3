using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Domain.Enums;

namespace SaaS3.Workflows.Domain.Entities;

public class WorkflowExecution : BaseEntity
{
    public Guid WorkflowId { get; set; }
    public Workflow Workflow { get; set; } = null!;
    public ExecutionStatus Status { get; set; } = ExecutionStatus.Pending;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public long? DurationSeconds { get; set; }
    public SlaStatus? SlaStatus { get; set; }
    public string? TriggeredById { get; set; }
    public string? TriggeredByType { get; set; }

    public ICollection<WorkflowExecutionLog> Logs { get; set; } = [];
}
