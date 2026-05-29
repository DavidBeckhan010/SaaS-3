using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Queries;

public sealed record GetWorkflowAnalyticsByIdQuery(Guid WorkflowId)
    : IQuery<Result<WorkflowAnalyticsByIdResponse>>;

public sealed record WorkflowAnalyticsByIdResponse(
    int TotalExecutions,
    int CompletedExecutions,
    int FailedExecutions,
    int PendingExecutions,
    int RunningExecutions,
    double AvgDurationSeconds,
    double? AvgSlaCompliancePercent,
    int SlaBreachedCount,
    int? SlaExpectedMinutes,
    int? SlaWarningMinutes,
    long? BestDurationSeconds,
    long? WorstDurationSeconds,
    double AvgNodeExecutionSeconds,
    List<WorkflowExecutionTrend> ExecutionTrend
);

public sealed class GetWorkflowAnalyticsByIdHandler
    : IRequestHandler<GetWorkflowAnalyticsByIdQuery, Result<WorkflowAnalyticsByIdResponse>>
{
    private readonly WorkflowsDbContext _context;

    public GetWorkflowAnalyticsByIdHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<WorkflowAnalyticsByIdResponse>> Handle(
        GetWorkflowAnalyticsByIdQuery request, CancellationToken ct)
    {
        var workflow = await _context.Workflows
            .FirstOrDefaultAsync(w => w.Id == request.WorkflowId, ct);
        if (workflow is null)
            return Result<WorkflowAnalyticsByIdResponse>.Failure(Error.NotFound("Workflow"));

        var executionsQuery = _context.Executions.Where(e => e.WorkflowId == request.WorkflowId);

        var totalExecutions = await executionsQuery.CountAsync(ct);
        var completedExecutions = await executionsQuery
            .CountAsync(e => e.Status == Domain.Enums.ExecutionStatus.Completed, ct);
        var failedExecutions = await executionsQuery
            .CountAsync(e => e.Status == Domain.Enums.ExecutionStatus.Failed, ct);
        var pendingExecutions = await executionsQuery
            .CountAsync(e => e.Status == Domain.Enums.ExecutionStatus.Pending, ct);
        var runningExecutions = await executionsQuery
            .CountAsync(e => e.Status == Domain.Enums.ExecutionStatus.Running, ct);

        var avgDurationSeconds = await executionsQuery
            .Where(e => e.DurationSeconds.HasValue)
            .AverageAsync(e => (double?)e.DurationSeconds.Value, ct) ?? 0;

        var bestDurationSeconds = await executionsQuery
            .Where(e => e.DurationSeconds.HasValue)
            .MinAsync(e => (long?)e.DurationSeconds.Value, ct);

        var worstDurationSeconds = await executionsQuery
            .Where(e => e.DurationSeconds.HasValue)
            .MaxAsync(e => (long?)e.DurationSeconds.Value, ct);

        var slaBreachedCount = await executionsQuery
            .CountAsync(e => e.SlaStatus == Domain.Enums.SlaStatus.Breached, ct);
        var totalSlaTracked = await executionsQuery
            .CountAsync(e => e.SlaStatus.HasValue, ct);
        var avgSlaCompliancePercent = totalSlaTracked > 0
            ? (double?)((double)(totalSlaTracked - slaBreachedCount) / totalSlaTracked * 100)
            : null;

        // Avg node execution time
        var avgNodeExecutionSeconds = await _context.Logs
            .Where(l => l.Execution.WorkflowId == request.WorkflowId && l.CompletedAt.HasValue)
            .AverageAsync(l => (double?)(l.CompletedAt!.Value - l.StartedAt).TotalSeconds, ct) ?? 0;

        // Trend last 30 days
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30).Date;
        var trend = await _context.Executions
            .Where(e => e.WorkflowId == request.WorkflowId && e.CreatedAt >= thirtyDaysAgo)
            .GroupBy(e => e.CreatedAt.Date)
            .Select(g => new WorkflowExecutionTrend(
                g.Key.ToString("yyyy-MM-dd"), g.Count()))
            .OrderBy(t => t.Period)
            .ToListAsync(ct);

        return Result<WorkflowAnalyticsByIdResponse>.Success(new WorkflowAnalyticsByIdResponse(
            totalExecutions, completedExecutions, failedExecutions,
            pendingExecutions, runningExecutions,
            avgDurationSeconds, avgSlaCompliancePercent, slaBreachedCount,
            workflow.SlaExpectedMinutes, workflow.SlaWarningMinutes,
            bestDurationSeconds, worstDurationSeconds,
            avgNodeExecutionSeconds, trend));
    }
}
