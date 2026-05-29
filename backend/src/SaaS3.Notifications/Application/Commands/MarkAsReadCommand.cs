using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Notifications.Persistence;

namespace SaaS3.Notifications.Application.Commands;

public sealed record MarkAsReadCommand(Guid Id, Guid UserId) : ICommand<Result<bool>>;

public sealed class MarkAsReadHandler : IRequestHandler<MarkAsReadCommand, Result<bool>>
{
    private readonly NotificationsDbContext _context;

    public MarkAsReadHandler(NotificationsDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(MarkAsReadCommand request, CancellationToken ct)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == request.Id && n.UserId == request.UserId, ct);

        if (notification is null) return Result<bool>.Failure(Error.NotFound("Notification"));

        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
