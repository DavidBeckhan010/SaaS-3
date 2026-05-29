using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Domain.Entities;
using SaaS3.Tasks.Persistence;

namespace SaaS3.Tasks.Application.Tasks.Queries;

public sealed record GetTaskByIdQuery(Guid Id) : IQuery<Result<TaskDetailResponse>>;

public sealed record ChecklistItem(Guid Id, string Title, bool IsCompleted, int Order);
public sealed record CommentItem(Guid Id, string Content, Guid UserId, DateTime CreatedAt);

public sealed record TaskDetailResponse(
    Guid Id, string Title, string? Description, string Status, string Priority,
    DateTime? DueDate, DateTime? CompletedAt,
    Guid? AssignedToId, string? AssignedToName,
    Guid CreatedById, string? Module,
    List<ChecklistItem> Checklists, List<CommentItem> Comments,
    DateTime CreatedAt, DateTime? UpdatedAt
);

public sealed class GetTaskByIdHandler : IRequestHandler<GetTaskByIdQuery, Result<TaskDetailResponse>>
{
    private readonly TasksDbContext _context;

    public GetTaskByIdHandler(TasksDbContext context) => _context = context;

    public async Task<Result<TaskDetailResponse>> Handle(GetTaskByIdQuery request, CancellationToken ct)
    {
        var task = await _context.Tasks
            .Include(t => t.Checklists.OrderBy(c => c.Order))
            .Include(t => t.Comments.OrderByDescending(c => c.CreatedAt))
            .FirstOrDefaultAsync(t => t.Id == request.Id, ct);

        if (task is null) return Result<TaskDetailResponse>.Failure(Error.NotFound("Task"));

        return Result<TaskDetailResponse>.Success(new TaskDetailResponse(
            task.Id, task.Title, task.Description, task.Status.ToString(), task.Priority.ToString(),
            task.DueDate, task.CompletedAt,
            task.AssignedToId, null,
            task.CreatedById, task.Module,
            task.Checklists.Select(c => new ChecklistItem(c.Id, c.Title, c.IsCompleted, c.Order)).ToList(),
            task.Comments.Select(c => new CommentItem(c.Id, c.Content, c.UserId, c.CreatedAt)).ToList(),
            task.CreatedAt, task.UpdatedAt));
    }
}
