using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Notifications.Persistence;

namespace SaaS3.Notifications.Application.Commands;

public sealed record MarkAllAsReadCommand(Guid UserId) : ICommand<Result<bool>>;

public sealed class MarkAllAsReadHandler : IRequestHandler<MarkAllAsReadCommand, Result<bool>>
{
    private readonly NotificationsDbContext _context;

    public MarkAllAsReadHandler(NotificationsDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(MarkAllAsReadCommand request, CancellationToken ct)
    {
        await _context.Notifications
            .Where(n => n.UserId == request.UserId && !n.IsRead)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(n => n.IsRead, true)
                .SetProperty(n => n.ReadAt, DateTime.UtcNow), ct);

        return Result<bool>.Success(true);
    }
}
