using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Domain.Entities;
using SaaS3.Tasks.Domain.Enums;
using SaaS3.Tasks.Persistence;

namespace SaaS3.Tasks.Application.Tasks.Commands;

public sealed record CreateTaskCommand(
    string Title, string? Description, string Priority, string? Module,
    Guid? AssignedToId, DateTime? DueDate, Guid CreatedById
) : ICommand<Result<TaskResponse>>;

public sealed class CreateTaskValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Priority).Must(p => Enum.TryParse<TaskPriority>(p, true, out _));
    }
}

public sealed record TaskResponse(
    Guid Id, string Title, string? Description, string Status, string Priority,
    DateTime? DueDate, Guid? AssignedToId, string? AssignedToName,
    string? Module, int ChecklistCount, int CompletedChecklistCount,
    int CommentCount, DateTime CreatedAt
);

public sealed class CreateTaskHandler : IRequestHandler<CreateTaskCommand, Result<TaskResponse>>
{
    private readonly TasksDbContext _context;

    public CreateTaskHandler(TasksDbContext context) => _context = context;

    public async Task<Result<TaskResponse>> Handle(CreateTaskCommand request, CancellationToken ct)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = Enum.Parse<TaskPriority>(request.Priority, true),
            Module = request.Module,
            AssignedToId = request.AssignedToId,
            DueDate = request.DueDate,
            CreatedById = request.CreatedById,
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(ct);

        return Result<TaskResponse>.Success(Map(task));
    }

    private static TaskResponse Map(TaskItem t) => new(
        t.Id, t.Title, t.Description, t.Status.ToString(), t.Priority.ToString(),
        t.DueDate, t.AssignedToId, null, t.Module,
        t.Checklists.Count, t.Checklists.Count(c => c.IsCompleted),
        t.Comments.Count, t.CreatedAt);
}
