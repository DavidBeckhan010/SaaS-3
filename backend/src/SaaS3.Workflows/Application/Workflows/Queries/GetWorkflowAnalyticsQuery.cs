using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Queries;

public sealed record GetWorkflowAnalyticsQuery(string? Module) : IQuery<Result<WorkflowAnalyticsResponse>>;

public sealed record WorkflowAnalyticsResponse(
    int TotalWorkflows,
    int ActiveWorkflows,
    int TotalExecutions,
    int CompletedExecutions,
    int FailedExecutions,
    double AvgDurationSeconds,
    double? AvgSlaCompliancePercent,
    int SlaBreachedCount,
    List<WorkflowExecutionTrend> ExecutionTrend,
    List<TopWorkflowItem> TopWorkflows
);

public sealed record WorkflowExecutionTrend(string Period, int Count);

public sealed record TopWorkflowItem(
    Guid Id, string Name, int ExecutionCount, double AvgDurationSeconds, int CompletedCount
);

public sealed class GetWorkflowAnalyticsHandler
    : IRequestHandler<GetWorkflowAnalyticsQuery, Result<WorkflowAnalyticsResponse>>
{
    private readonly WorkflowsDbContext _context;

    public GetWorkflowAnalyticsHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<WorkflowAnalyticsResponse>> Handle(GetWorkflowAnalyticsQuery request, CancellationToken ct)
    {
        var workflowsQuery = _context.Workflows.AsQueryable();
        if (!string.IsNullOrWhiteSpace(request.Module))
            workflowsQuery = workflowsQuery.Where(w => w.Module == request.Module);

        var totalWorkflows = await workflowsQuery.CountAsync(ct);
        var activeWorkflows = await workflowsQuery.CountAsync(w => w.Status == Domain.Enums.WorkflowStatus.Active, ct);

        var executionsQuery = _context.Executions.AsQueryable();
        if (!string.IsNullOrWhiteSpace(request.Module))
            executionsQuery = executionsQuery.Where(e => e.Workflow.Module == request.Module);

        var totalExecutions = await executionsQuery.CountAsync(ct);
        var completedExecutions = await executionsQuery
            .CountAsync(e => e.Status == Domain.Enums.ExecutionStatus.Completed, ct);
        var failedExecutions = await executionsQuery
            .CountAsync(e => e.Status == Domain.Enums.ExecutionStatus.Failed, ct);

        var avgDurationSeconds = await executionsQuery
            .Where(e => e.DurationSeconds.HasValue)
            .AverageAsync(e => (double?)e.DurationSeconds.Value, ct) ?? 0;

        var slaBreachedCount = await executionsQuery
            .CountAsync(e => e.SlaStatus == Domain.Enums.SlaStatus.Breached, ct);

        var totalSlaTracked = await executionsQuery
            .CountAsync(e => e.SlaStatus.HasValue, ct);
        var avgSlaCompliancePercent = totalSlaTracked > 0
            ? (double?)((double)(totalSlaTracked - slaBreachedCount) / totalSlaTracked * 100)
            : null;

        // Execution trend (last 7 days)
        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7).Date;
        var trend = await _context.Executions
            .Where(e => e.CreatedAt >= sevenDaysAgo)
            .GroupBy(e => e.CreatedAt.Date)
            .Select(g => new WorkflowExecutionTrend(
                g.Key.ToString("yyyy-MM-dd"), g.Count()))
            .OrderBy(t => t.Period)
            .ToListAsync(ct);

        // Top workflows by execution count
        var topWorkflows = await _context.Workflows
            .Where(w => w.Executions.Count > 0)
            .OrderByDescending(w => w.Executions.Count)
            .Take(10)
            .Select(w => new TopWorkflowItem(
                w.Id, w.Name,
                w.Executions.Count,
                w.Executions.Where(e => e.DurationSeconds.HasValue)
                    .Average(e => (double?)e.DurationSeconds.Value) ?? 0,
                w.Executions.Count(e => e.Status == Domain.Enums.ExecutionStatus.Completed)))
            .ToListAsync(ct);

        return Result<WorkflowAnalyticsResponse>.Success(new WorkflowAnalyticsResponse(
            totalWorkflows, activeWorkflows,
            totalExecutions, completedExecutions, failedExecutions,
            avgDurationSeconds, avgSlaCompliancePercent, slaBreachedCount,
            trend, topWorkflows));
    }
}
