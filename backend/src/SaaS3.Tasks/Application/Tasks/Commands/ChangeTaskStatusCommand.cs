using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Domain.Enums;
using SaaS3.Tasks.Persistence;

namespace SaaS3.Tasks.Application.Tasks.Commands;

public sealed record ChangeTaskStatusCommand(Guid Id, string Status) : ICommand<Result<bool>>;

public sealed class ChangeTaskStatusHandler : IRequestHandler<ChangeTaskStatusCommand, Result<bool>>
{
    private readonly TasksDbContext _context;

    public ChangeTaskStatusHandler(TasksDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(ChangeTaskStatusCommand request, CancellationToken ct)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id, ct);
        if (task is null) return Result<bool>.Failure(Error.NotFound("Task"));

        task.Status = Enum.Parse<TaskStatusEnum>(request.Status, true);
        if (task.Status == TaskStatusEnum.Completed)
            task.CompletedAt = DateTime.UtcNow;
        else
            task.CompletedAt = null;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
