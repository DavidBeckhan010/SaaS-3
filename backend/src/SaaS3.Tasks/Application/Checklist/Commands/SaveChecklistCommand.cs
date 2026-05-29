using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Domain.Entities;
using SaaS3.Tasks.Persistence;

namespace SaaS3.Tasks.Application.Checklist.Commands;

public sealed record ChecklistItemInput(Guid? Id, string Title, bool IsCompleted, int Order);

public sealed record SaveChecklistCommand(Guid TaskId, List<ChecklistItemInput> Items)
    : ICommand<Result<bool>>;

public sealed class SaveChecklistValidator : AbstractValidator<SaveChecklistCommand>
{
    public SaveChecklistValidator() => RuleFor(x => x.TaskId).NotEmpty();
}

public sealed class SaveChecklistHandler : IRequestHandler<SaveChecklistCommand, Result<bool>>
{
    private readonly TasksDbContext _context;

    public SaveChecklistHandler(TasksDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(SaveChecklistCommand request, CancellationToken ct)
    {
        var task = await _context.Tasks
            .Include(t => t.Checklists)
            .FirstOrDefaultAsync(t => t.Id == request.TaskId, ct);

        if (task is null) return Result<bool>.Failure(Error.NotFound("Task"));

        var incomingIds = request.Items.Where(i => i.Id.HasValue).Select(i => i.Id!.Value).ToHashSet();
        var toRemove = task.Checklists.Where(c => !incomingIds.Contains(c.Id)).ToList();
        foreach (var item in toRemove)
            _context.Checklists.Remove(item);

        foreach (var item in request.Items)
        {
            if (item.Id.HasValue)
            {
                var existing = task.Checklists.FirstOrDefault(c => c.Id == item.Id.Value);
                if (existing is not null)
                {
                    existing.Title = item.Title;
                    existing.IsCompleted = item.IsCompleted;
                    existing.Order = item.Order;
                }
            }
            else
            {
                task.Checklists.Add(new TaskChecklist
                {
                    TaskItemId = task.Id,
                    Title = item.Title,
                    IsCompleted = item.IsCompleted,
                    Order = item.Order,
                });
            }
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
