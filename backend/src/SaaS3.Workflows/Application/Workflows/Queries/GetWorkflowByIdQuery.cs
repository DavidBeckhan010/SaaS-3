using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Queries;

public sealed record GetWorkflowByIdQuery(Guid Id) : IQuery<Result<WorkflowDetailResponse>>;

public sealed record NodeItem(
    Guid Id, string Label, string Type, double PositionX, double PositionY, string? Config
);

public sealed record EdgeItem(
    Guid Id, Guid SourceNodeId, Guid TargetNodeId, string? Label, string? Condition
);

public sealed record WorkflowDetailResponse(
    Guid Id, string Name, string? Description, string? Module,
    string Status, int Version, List<NodeItem> Nodes, List<EdgeItem> Edges,
    int? SlaExpectedMinutes, int? SlaWarningMinutes,
    DateTime CreatedAt
);

public sealed class GetWorkflowByIdHandler : IRequestHandler<GetWorkflowByIdQuery, Result<WorkflowDetailResponse>>
{
    private readonly WorkflowsDbContext _context;

    public GetWorkflowByIdHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<WorkflowDetailResponse>> Handle(GetWorkflowByIdQuery request, CancellationToken ct)
    {
        var workflow = await _context.Workflows
            .Include(w => w.Nodes)
            .Include(w => w.Edges)
            .FirstOrDefaultAsync(w => w.Id == request.Id, ct);

        if (workflow is null) return Result<WorkflowDetailResponse>.Failure(Error.NotFound("Workflow"));

        return Result<WorkflowDetailResponse>.Success(new WorkflowDetailResponse(
            workflow.Id, workflow.Name, workflow.Description, workflow.Module,
            workflow.Status.ToString(), workflow.Version,
            workflow.Nodes.Select(n => new NodeItem(
                n.Id, n.Label, n.Type.ToString(), n.PositionX, n.PositionY, n.Config)).ToList(),
            workflow.Edges.Select(e => new EdgeItem(
                e.Id, e.SourceNodeId, e.TargetNodeId, e.Label, e.Condition)).ToList(),
            workflow.SlaExpectedMinutes, workflow.SlaWarningMinutes,
            workflow.CreatedAt));
    }
}
