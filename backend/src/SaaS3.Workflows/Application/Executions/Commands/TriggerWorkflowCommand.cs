using FluentValidation;
using Hangfire;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Domain.Entities;
using SaaS3.Workflows.Domain.Enums;
using SaaS3.Workflows.Infrastructure;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Executions.Commands;

public sealed record TriggerWorkflowCommand(Guid WorkflowId, string? TriggeredById, string? TriggeredByType)
    : ICommand<Result<Guid>>;

public sealed class TriggerWorkflowValidator : AbstractValidator<TriggerWorkflowCommand>
{
    public TriggerWorkflowValidator() => RuleFor(x => x.WorkflowId).NotEmpty();
}

public sealed class TriggerWorkflowHandler : IRequestHandler<TriggerWorkflowCommand, Result<Guid>>
{
    private readonly WorkflowsDbContext _context;
    private readonly IBackgroundJobClient _backgroundJobs;

    public TriggerWorkflowHandler(WorkflowsDbContext context, IBackgroundJobClient backgroundJobs)
    {
        _context = context;
        _backgroundJobs = backgroundJobs;
    }

    public async Task<Result<Guid>> Handle(TriggerWorkflowCommand request, CancellationToken ct)
    {
        var workflow = await _context.Workflows
            .Include(w => w.Nodes)
            .Include(w => w.Edges)
            .FirstOrDefaultAsync(w => w.Id == request.WorkflowId, ct);

        if (workflow is null) return Result<Guid>.Failure(Error.NotFound("Workflow"));
        if (workflow.Status != WorkflowStatus.Active)
            return Result<Guid>.Failure(Error.Validation("Workflow is not active"));

        var execution = new WorkflowExecution
        {
            WorkflowId = workflow.Id,
            Status = ExecutionStatus.Pending,
            TriggeredById = request.TriggeredById,
            TriggeredByType = request.TriggeredByType,
        };

        _context.Executions.Add(execution);
        await _context.SaveChangesAsync(ct);

        // Enqueue Hangfire job to process the execution
        _backgroundJobs.Enqueue<WorkflowExecutionEngine>(engine =>
            engine.ExecuteAsync(execution.Id, CancellationToken.None));

        return Result<Guid>.Success(execution.Id);
    }
}
