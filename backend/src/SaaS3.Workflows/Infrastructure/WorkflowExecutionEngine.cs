using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SaaS3.Workflows.Domain.Entities;
using SaaS3.Workflows.Domain.Enums;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Infrastructure;

public class WorkflowExecutionEngine
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WorkflowExecutionEngine> _logger;

    public WorkflowExecutionEngine(IServiceScopeFactory scopeFactory, ILogger<WorkflowExecutionEngine> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid executionId, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<WorkflowsDbContext>();

        var execution = await context.Executions
            .Include(e => e.Workflow).ThenInclude(w => w.Nodes)
            .Include(e => e.Workflow).ThenInclude(w => w.Edges)
            .Include(e => e.Logs)
            .FirstOrDefaultAsync(e => e.Id == executionId, ct);

        if (execution is null)
        {
            _logger.LogError("Execution {ExecutionId} not found", executionId);
            return;
        }

        execution.Status = ExecutionStatus.Running;
        execution.StartedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(ct);

        try
        {
            var workflow = execution.Workflow;
            var nodes = workflow.Nodes.OrderBy(n => n.PositionX).ToList();
            var edges = workflow.Edges.ToList();

            var triggerNode = nodes.FirstOrDefault(n => n.Type == WorkflowNodeType.Trigger);
            if (triggerNode is null)
            {
                await LogAndFail(context, execution, null, "No trigger node found", ct);
                return;
            }

            var currentNodeId = triggerNode.Id;

            while (true)
            {
                var node = nodes.FirstOrDefault(n => n.Id == currentNodeId);
                if (node is null) break;

                var log = new WorkflowExecutionLog
                {
                    ExecutionId = execution.Id,
                    NodeId = node.Id,
                    Status = "Running",
                    Message = $"Processing node: {node.Label} ({node.Type})",
                    StartedAt = DateTime.UtcNow,
                };
                context.Logs.Add(log);
                await context.SaveChangesAsync(ct);

                await Task.Delay(200, ct);

                log.Status = "Completed";
                log.CompletedAt = DateTime.UtcNow;
                log.Message = $"Node '{node.Label}' completed successfully";

                if (node.Type == WorkflowNodeType.Finish) break;

                var outEdge = edges.FirstOrDefault(e => e.SourceNodeId == node.Id);
                currentNodeId = outEdge?.TargetNodeId ?? Guid.Empty;

                if (currentNodeId == Guid.Empty) break;
            }

            execution.Status = ExecutionStatus.Completed;
            execution.CompletedAt = DateTime.UtcNow;
            await context.SaveChangesAsync(ct);

            // Calculate duration and SLA after completion
            await CalculateSla(context, execution, ct);

            _logger.LogInformation("Workflow execution {ExecutionId} completed", executionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Workflow execution {ExecutionId} failed", executionId);

            execution.Status = ExecutionStatus.Failed;
            execution.CompletedAt = DateTime.UtcNow;

            context.Logs.Add(new WorkflowExecutionLog
            {
                ExecutionId = execution.Id,
                Status = "Failed",
                Message = ex.Message,
                StartedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow,
            });

            await context.SaveChangesAsync(ct);

            // Calculate duration and SLA even on failure
            await CalculateSla(context, execution, ct);
        }
    }

    private static async Task CalculateSla(WorkflowsDbContext context, WorkflowExecution execution, CancellationToken ct)
    {
        if (execution.StartedAt.HasValue && execution.CompletedAt.HasValue)
        {
            execution.DurationSeconds = (long)(execution.CompletedAt.Value - execution.StartedAt.Value).TotalSeconds;
        }

        if (execution.StartedAt.HasValue && execution.CompletedAt.HasValue)
        {
            var workflow = await context.Workflows.FirstOrDefaultAsync(w => w.Id == execution.WorkflowId, ct);
            if (workflow?.SlaExpectedMinutes is > 0)
            {
                var durationMinutes = (execution.CompletedAt.Value - execution.StartedAt.Value).TotalMinutes;
                var warningThreshold = workflow.SlaWarningMinutes ?? (int)(workflow.SlaExpectedMinutes * 0.8);

                if (durationMinutes > workflow.SlaExpectedMinutes)
                    execution.SlaStatus = Domain.Enums.SlaStatus.Breached;
                else if (durationMinutes > warningThreshold)
                    execution.SlaStatus = Domain.Enums.SlaStatus.Warning;
                else
                    execution.SlaStatus = Domain.Enums.SlaStatus.Compliant;
            }
        }

        await context.SaveChangesAsync(ct);
    }

    private static async Task LogAndFail(WorkflowsDbContext context, WorkflowExecution execution,
        Guid? nodeId, string message, CancellationToken ct)
    {
        execution.Status = ExecutionStatus.Failed;
        execution.CompletedAt = DateTime.UtcNow;
        context.Logs.Add(new WorkflowExecutionLog
        {
            ExecutionId = execution.Id,
            NodeId = nodeId,
            Status = "Failed",
            Message = message,
            StartedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow,
        });
        await context.SaveChangesAsync(ct);
    }
}
