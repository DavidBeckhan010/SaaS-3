using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Domain.Enums;
using SaaS3.Tasks.Persistence;

namespace SaaS3.Tasks.Application.Tasks.Commands;

public sealed record UpdateTaskCommand(
    Guid Id, string Title, string? Description, string Priority,
    Guid? AssignedToId, DateTime? DueDate
) : ICommand<Result<TaskResponse>>;

public sealed class UpdateTaskValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
    }
}

public sealed class UpdateTaskHandler : IRequestHandler<UpdateTaskCommand, Result<TaskResponse>>
{
    private readonly TasksDbContext _context;

    public UpdateTaskHandler(TasksDbContext context) => _context = context;

    public async Task<Result<TaskResponse>> Handle(UpdateTaskCommand request, CancellationToken ct)
    {
        var task = await _context.Tasks
            .Include(t => t.Checklists).Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (task is null) return Result<TaskResponse>.Failure(Error.NotFound("Task"));

        task.Title = request.Title;
        task.Description = request.Description;
        task.Priority = Enum.Parse<TaskPriority>(request.Priority, true);
        task.AssignedToId = request.AssignedToId;
        task.DueDate = request.DueDate;

        await _context.SaveChangesAsync(ct);

        return Result<TaskResponse>.Success(new TaskResponse(
            task.Id, task.Title, task.Description, task.Status.ToString(), task.Priority.ToString(),
            task.DueDate, task.AssignedToId, null, task.Module,
            task.Checklists.Count, task.Checklists.Count(c => c.IsCompleted),
            task.Comments.Count, task.CreatedAt));
    }
}
