using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Domain.Enums;

namespace SaaS3.Workflows.Domain.Entities;

public class WorkflowNode : BaseEntity
{
    public Guid WorkflowId { get; set; }
    public Workflow Workflow { get; set; } = null!;
    public WorkflowNodeType Type { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? Config { get; set; }
    public double PositionX { get; set; }
    public double PositionY { get; set; }
}
