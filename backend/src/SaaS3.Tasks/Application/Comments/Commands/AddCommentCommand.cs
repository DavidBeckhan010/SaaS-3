using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Domain.Entities;
using SaaS3.Tasks.Persistence;

namespace SaaS3.Tasks.Application.Comments.Commands;

public sealed record AddCommentCommand(Guid TaskId, string Content, Guid UserId)
    : ICommand<Result<CommentResponse>>;

public sealed record CommentResponse(Guid Id, string Content, Guid UserId, DateTime CreatedAt);

public sealed class AddCommentValidator : AbstractValidator<AddCommentCommand>
{
    public AddCommentValidator()
    {
        RuleFor(x => x.TaskId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty().MaximumLength(2000);
    }
}

public sealed class AddCommentHandler : IRequestHandler<AddCommentCommand, Result<CommentResponse>>
{
    private readonly TasksDbContext _context;

    public AddCommentHandler(TasksDbContext context) => _context = context;

    public async Task<Result<CommentResponse>> Handle(AddCommentCommand request, CancellationToken ct)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == request.TaskId, ct);
        if (task is null) return Result<CommentResponse>.Failure(Error.NotFound("Task"));

        var comment = new TaskComment
        {
            TaskItemId = request.TaskId,
            Content = request.Content,
            UserId = request.UserId,
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync(ct);

        return Result<CommentResponse>.Success(new CommentResponse(
            comment.Id, comment.Content, comment.UserId, comment.CreatedAt));
    }
}
