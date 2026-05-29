using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Workflows.Domain.Entities;

public class WorkflowEdge : BaseEntity
{
    public Guid WorkflowId { get; set; }
    public Workflow Workflow { get; set; } = null!;
    public Guid SourceNodeId { get; set; }
    public Guid TargetNodeId { get; set; }
    public string? Label { get; set; }
    public string? Condition { get; set; }
}
