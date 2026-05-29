using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Queries;

public sealed record GetWorkflowsQuery(string? Module) : IQuery<Result<List<WorkflowListItem>>>;

public sealed record WorkflowListItem(
    Guid Id, string Name, string? Description, string? Module,
    string Status, int Version, int NodeCount, int ExecutionCount,
    int? SlaExpectedMinutes, int? SlaWarningMinutes,
    DateTime CreatedAt
);

public sealed class GetWorkflowsHandler : IRequestHandler<GetWorkflowsQuery, Result<List<WorkflowListItem>>>
{
    private readonly WorkflowsDbContext _context;

    public GetWorkflowsHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<List<WorkflowListItem>>> Handle(GetWorkflowsQuery request, CancellationToken ct)
    {
        var query = _context.Workflows
            .Include(w => w.Nodes)
            .Include(w => w.Executions)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Module))
            query = query.Where(w => w.Module == request.Module);

        var items = await query
            .OrderByDescending(w => w.CreatedAt)
            .Select(w => new WorkflowListItem(
                w.Id, w.Name, w.Description, w.Module,
                w.Status.ToString(), w.Version, w.Nodes.Count, w.Executions.Count,
                w.SlaExpectedMinutes, w.SlaWarningMinutes,
                w.CreatedAt))
            .ToListAsync(ct);

        return Result<List<WorkflowListItem>>.Success(items);
    }
}
