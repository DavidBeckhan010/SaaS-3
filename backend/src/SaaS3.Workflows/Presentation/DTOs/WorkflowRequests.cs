namespace SaaS3.Workflows.Presentation.DTOs;

public sealed record CreateWorkflowRequest(
    string Name, string? Description, string? Module,
    int? SlaExpectedMinutes, int? SlaWarningMinutes);

public sealed record UpdateWorkflowRequest(
    string Name, string? Description,
    int? SlaExpectedMinutes, int? SlaWarningMinutes);
public sealed record ChangeStatusRequest(string Status);

public sealed record DiagramNodeInput(Guid? Id, string Label, string Type, double PositionX, double PositionY, string? Config);
public sealed record DiagramEdgeInput(Guid? Id, Guid SourceNodeId, Guid TargetNodeId, string? Label, string? Condition);
public sealed record SaveDiagramRequest(List<DiagramNodeInput> Nodes, List<DiagramEdgeInput> Edges);

public sealed record TriggerWorkflowRequest(string? TriggeredById, string? TriggeredByType = "manual");
