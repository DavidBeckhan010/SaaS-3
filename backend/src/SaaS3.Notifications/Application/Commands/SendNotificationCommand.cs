using FluentValidation;
using MediatR;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Notifications.Domain.Entities;
using SaaS3.Notifications.Domain.Enums;
using SaaS3.Notifications.Infrastructure;
using SaaS3.Notifications.Persistence;

namespace SaaS3.Notifications.Application.Commands;

public sealed record SendNotificationCommand(
    Guid UserId, string Title, string Message, string Type,
    string? Module, string? ActionUrl
) : ICommand<Result<Guid>>;

public sealed class SendNotificationValidator : AbstractValidator<SendNotificationCommand>
{
    public SendNotificationValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Message).NotEmpty().MaximumLength(2000);
    }
}

public sealed class SendNotificationHandler : IRequestHandler<SendNotificationCommand, Result<Guid>>
{
    private readonly NotificationsDbContext _context;
    private readonly INotificationSender _sender;

    public SendNotificationHandler(NotificationsDbContext context, INotificationSender sender)
    {
        _context = context;
        _sender = sender;
    }

    public async Task<Result<Guid>> Handle(SendNotificationCommand request, CancellationToken ct)
    {
        var notification = new Notification
        {
            UserId = request.UserId,
            Title = request.Title,
            Message = request.Message,
            Type = Enum.Parse<NotificationType>(request.Type, true),
            Module = request.Module,
            ActionUrl = request.ActionUrl,
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync(ct);

        await _sender.SendToUserAsync(request.UserId, new
        {
            notification.Id,
            notification.Title,
            notification.Message,
            Type = notification.Type.ToString(),
            notification.Module,
            notification.ActionUrl,
            notification.IsRead,
            notification.CreatedAt,
        }, ct);

        return Result<Guid>.Success(notification.Id);
    }
}
