using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Commands;

public sealed record UpdateWorkflowCommand(
    Guid Id, string Name, string? Description,
    int? SlaExpectedMinutes, int? SlaWarningMinutes)
    : ICommand<Result<WorkflowResponse>>;

public sealed class UpdateWorkflowValidator : AbstractValidator<UpdateWorkflowCommand>
{
    public UpdateWorkflowValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateWorkflowHandler : IRequestHandler<UpdateWorkflowCommand, Result<WorkflowResponse>>
{
    private readonly WorkflowsDbContext _context;

    public UpdateWorkflowHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<WorkflowResponse>> Handle(UpdateWorkflowCommand request, CancellationToken ct)
    {
        var workflow = await _context.Workflows.Include(w => w.Nodes)
            .FirstOrDefaultAsync(w => w.Id == request.Id, ct);

        if (workflow is null) return Result<WorkflowResponse>.Failure(Error.NotFound("Workflow"));

        workflow.Name = request.Name;
        workflow.Description = request.Description;
        workflow.SlaExpectedMinutes = request.SlaExpectedMinutes;
        workflow.SlaWarningMinutes = request.SlaWarningMinutes;

        await _context.SaveChangesAsync(ct);

        return Result<WorkflowResponse>.Success(new WorkflowResponse(
            workflow.Id, workflow.Name, workflow.Description, workflow.Module,
            workflow.Status.ToString(), workflow.Version, workflow.Nodes.Count,
            workflow.SlaExpectedMinutes, workflow.SlaWarningMinutes,
            workflow.CreatedAt));
    }
}
