using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Persistence;

namespace SaaS3.Tasks.Application.Tasks.Queries;

public sealed record GetTasksQuery(
    string? Status, string? Priority, Guid? AssignedToId, string? Module, string? Search
) : IQuery<Result<List<TaskListItem>>>;

public sealed record TaskListItem(
    Guid Id, string Title, string Status, string Priority,
    DateTime? DueDate, Guid? AssignedToId, string? AssignedToName,
    int ChecklistCount, int CompletedChecklistCount,
    int CommentCount, DateTime CreatedAt
);

public sealed class GetTasksHandler : IRequestHandler<GetTasksQuery, Result<List<TaskListItem>>>
{
    private readonly TasksDbContext _context;

    public GetTasksHandler(TasksDbContext context) => _context = context;

    public async Task<Result<List<TaskListItem>>> Handle(GetTasksQuery request, CancellationToken ct)
    {
        var query = _context.Tasks
            .Include(t => t.Checklists)
            .Include(t => t.Comments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(t => t.Status.ToString() == request.Status);
        if (!string.IsNullOrWhiteSpace(request.Priority))
            query = query.Where(t => t.Priority.ToString() == request.Priority);
        if (request.AssignedToId.HasValue)
            query = query.Where(t => t.AssignedToId == request.AssignedToId);
        if (!string.IsNullOrWhiteSpace(request.Module))
            query = query.Where(t => t.Module == request.Module);
        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(t => t.Title.Contains(request.Search));

        var tasks = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskListItem(
                t.Id, t.Title, t.Status.ToString(), t.Priority.ToString(),
                t.DueDate, t.AssignedToId, null,
                t.Checklists.Count, t.Checklists.Count(c => c.IsCompleted),
                t.Comments.Count, t.CreatedAt))
            .ToListAsync(ct);

        return Result<List<TaskListItem>>.Success(tasks);
    }
}
