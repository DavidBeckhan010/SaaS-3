using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Executions.Queries;

public sealed record GetExecutionsQuery(Guid WorkflowId) : IQuery<Result<List<ExecutionItem>>>;

public sealed record ExecutionItem(
    Guid Id, string Status, DateTime? StartedAt, DateTime? CompletedAt,
    long? DurationSeconds, string? SlaStatus,
    string? TriggeredById, string? TriggeredByType, int LogCount, DateTime CreatedAt
);

public sealed class GetExecutionsHandler : IRequestHandler<GetExecutionsQuery, Result<List<ExecutionItem>>>
{
    private readonly WorkflowsDbContext _context;

    public GetExecutionsHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<List<ExecutionItem>>> Handle(GetExecutionsQuery request, CancellationToken ct)
    {
        var items = await _context.Executions
            .Include(e => e.Logs)
            .Where(e => e.WorkflowId == request.WorkflowId)
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new ExecutionItem(
                e.Id, e.Status.ToString(), e.StartedAt, e.CompletedAt,
                e.DurationSeconds, e.SlaStatus.ToString(),
                e.TriggeredById, e.TriggeredByType, e.Logs.Count, e.CreatedAt))
            .ToListAsync(ct);

        return Result<List<ExecutionItem>>.Success(items);
    }
}
