using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Domain.Enums;

namespace SaaS3.Workflows.Domain.Entities;

public class Workflow : AggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Module { get; set; }
    public WorkflowStatus Status { get; set; } = WorkflowStatus.Draft;
    public int Version { get; set; } = 1;
    public int? SlaExpectedMinutes { get; set; }
    public int? SlaWarningMinutes { get; set; }

    public ICollection<WorkflowNode> Nodes { get; set; } = [];
    public ICollection<WorkflowEdge> Edges { get; set; } = [];
    public ICollection<WorkflowExecution> Executions { get; set; } = [];
}
