using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Persistence;

namespace SaaS3.Tasks.Application.Tasks.Commands;

public sealed record DeleteTaskCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class DeleteTaskHandler : IRequestHandler<DeleteTaskCommand, Result<bool>>
{
    private readonly TasksDbContext _context;

    public DeleteTaskHandler(TasksDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(DeleteTaskCommand request, CancellationToken ct)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id, ct);
        if (task is null) return Result<bool>.Failure(Error.NotFound("Task"));

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
