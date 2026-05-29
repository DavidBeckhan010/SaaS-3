using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Persistence;

namespace SaaS3.Workflows.Application.Workflows.Commands;

public sealed record DeleteWorkflowCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class DeleteWorkflowHandler : IRequestHandler<DeleteWorkflowCommand, Result<bool>>
{
    private readonly WorkflowsDbContext _context;

    public DeleteWorkflowHandler(WorkflowsDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(DeleteWorkflowCommand request, CancellationToken ct)
    {
        var workflow = await _context.Workflows.FirstOrDefaultAsync(w => w.Id == request.Id, ct);
        if (workflow is null) return Result<bool>.Failure(Error.NotFound("Workflow"));

        _context.Workflows.Remove(workflow);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
