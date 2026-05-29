using FluentValidation;
using MediatR;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Domain.Entities;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Commands;

public sealed record CreateWorkflowCommand(
    string Name, string? Description, string? Module,
    int? SlaExpectedMinutes, int? SlaWarningMinutes)
    : ICommand<Result<WorkflowResponse>>;

public sealed record WorkflowResponse(
    Guid Id, string Name, string? Description, string? Module,
    string Status, int Version, int NodeCount,
    int? SlaExpectedMinutes, int? SlaWarningMinutes,
    DateTime CreatedAt
);

public sealed class CreateWorkflowValidator : AbstractValidator<CreateWorkflowCommand>
{
    public CreateWorkflowValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
}

public sealed class CreateWorkflowHandler : IRequestHandler<CreateWorkflowCommand, Result<WorkflowResponse>>
{
    private readonly WorkflowsDbContext _context;

    public CreateWorkflowHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<WorkflowResponse>> Handle(CreateWorkflowCommand request, CancellationToken ct)
    {
        var workflow = new Domain.Entities.Workflow
        {
            Name = request.Name,
            Description = request.Description,
            Module = request.Module,
            SlaExpectedMinutes = request.SlaExpectedMinutes,
            SlaWarningMinutes = request.SlaWarningMinutes,
        };

        _context.Workflows.Add(workflow);
        await _context.SaveChangesAsync(ct);

        return Result<WorkflowResponse>.Success(new WorkflowResponse(
            workflow.Id, workflow.Name, workflow.Description, workflow.Module,
            workflow.Status.ToString(), workflow.Version, 0,
            workflow.SlaExpectedMinutes, workflow.SlaWarningMinutes,
            workflow.CreatedAt));
    }
}
