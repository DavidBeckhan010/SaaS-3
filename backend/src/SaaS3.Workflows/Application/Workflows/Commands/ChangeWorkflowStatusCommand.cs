using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Domain.Enums;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Commands;

public sealed record ChangeWorkflowStatusCommand(Guid Id, string Status) : ICommand<Result<bool>>;

public sealed class ChangeWorkflowStatusHandler : IRequestHandler<ChangeWorkflowStatusCommand, Result<bool>>
{
    private readonly WorkflowsDbContext _context;

    public ChangeWorkflowStatusHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(ChangeWorkflowStatusCommand request, CancellationToken ct)
    {
        var workflow = await _context.Workflows.FirstOrDefaultAsync(w => w.Id == request.Id, ct);
        if (workflow is null) return Result<bool>.Failure(Error.NotFound("Workflow"));

        workflow.Status = Enum.Parse<WorkflowStatus>(request.Status, true);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
