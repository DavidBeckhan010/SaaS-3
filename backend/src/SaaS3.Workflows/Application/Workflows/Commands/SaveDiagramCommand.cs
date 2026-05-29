using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Domain.Entities;
using SaaS3.Workflows.Domain.Enums;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Commands;

public sealed record DiagramNodeItem(
    Guid? Id, string Label, string Type, double PositionX, double PositionY, string? Config
);

public sealed record DiagramEdgeItem(
    Guid? Id, Guid SourceNodeId, Guid TargetNodeId, string? Label, string? Condition
);

public sealed record SaveDiagramCommand(
    Guid WorkflowId, List<DiagramNodeItem> Nodes, List<DiagramEdgeItem> Edges
) : ICommand<Result<bool>>;

public sealed class SaveDiagramValidator : AbstractValidator<SaveDiagramCommand>
{
    public SaveDiagramValidator() => RuleFor(x => x.WorkflowId).NotEmpty();
}

public sealed class SaveDiagramHandler : IRequestHandler<SaveDiagramCommand, Result<bool>>
{
    private readonly WorkflowsDbContext _context;

    public SaveDiagramHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(SaveDiagramCommand request, CancellationToken ct)
    {
        var workflow = await _context.Workflows
            .Include(w => w.Nodes)
            .Include(w => w.Edges)
            .FirstOrDefaultAsync(w => w.Id == request.WorkflowId, ct);

        if (workflow is null) return Result<bool>.Failure(Error.NotFound("Workflow"));

        // Sync nodes
        var incomingNodeIds = request.Nodes.Where(n => n.Id.HasValue).Select(n => n.Id!.Value).ToHashSet();
        var nodesToRemove = workflow.Nodes.Where(n => !incomingNodeIds.Contains(n.Id)).ToList();
        foreach (var n in nodesToRemove) _context.Nodes.Remove(n);

        foreach (var item in request.Nodes)
        {
            if (item.Id.HasValue)
            {
                var existing = workflow.Nodes.FirstOrDefault(n => n.Id == item.Id.Value);
                if (existing is not null)
                {
                    existing.Label = item.Label;
                    existing.Type = Enum.Parse<WorkflowNodeType>(item.Type, true);
                    existing.PositionX = item.PositionX;
                    existing.PositionY = item.PositionY;
                    existing.Config = item.Config;
                }
            }
            else
            {
                workflow.Nodes.Add(new WorkflowNode
                {
                    WorkflowId = workflow.Id,
                    Label = item.Label,
                    Type = Enum.Parse<WorkflowNodeType>(item.Type, true),
                    PositionX = item.PositionX,
                    PositionY = item.PositionY,
                    Config = item.Config,
                });
            }
        }

        // Sync edges
        var incomingEdgeIds = request.Edges.Where(e => e.Id.HasValue).Select(e => e.Id!.Value).ToHashSet();
        var edgesToRemove = workflow.Edges.Where(e => !incomingEdgeIds.Contains(e.Id)).ToList();
        foreach (var e in edgesToRemove) _context.Edges.Remove(e);

        foreach (var item in request.Edges)
        {
            if (item.Id.HasValue)
            {
                var existing = workflow.Edges.FirstOrDefault(e => e.Id == item.Id.Value);
                if (existing is not null)
                {
                    existing.SourceNodeId = item.SourceNodeId;
                    existing.TargetNodeId = item.TargetNodeId;
                    existing.Label = item.Label;
                    existing.Condition = item.Condition;
                }
            }
            else
            {
                workflow.Edges.Add(new WorkflowEdge
                {
                    WorkflowId = workflow.Id,
                    SourceNodeId = item.SourceNodeId,
                    TargetNodeId = item.TargetNodeId,
                    Label = item.Label,
                    Condition = item.Condition,
                });
            }
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
