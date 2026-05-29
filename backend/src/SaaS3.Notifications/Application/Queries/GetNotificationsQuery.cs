using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Notifications.Persistence;

namespace SaaS3.Notifications.Application.Queries;

public sealed record GetNotificationsQuery(Guid UserId, bool? UnreadOnly, int Take = 20)
    : IQuery<Result<List<NotificationItem>>>;

public sealed record NotificationItem(
    Guid Id, string Title, string Message, string Type,
    string? Module, string? ActionUrl, bool IsRead,
    DateTime CreatedAt, DateTime? ReadAt
);

public sealed class GetNotificationsHandler
    : IRequestHandler<GetNotificationsQuery, Result<List<NotificationItem>>>
{
    private readonly NotificationsDbContext _context;

    public GetNotificationsHandler(NotificationsDbContext context) => _context = context;

    public async Task<Result<List<NotificationItem>>> Handle(
        GetNotificationsQuery request, CancellationToken ct)
    {
        var query = _context.Notifications
            .Where(n => n.UserId == request.UserId)
            .AsQueryable();

        if (request.UnreadOnly == true)
            query = query.Where(n => !n.IsRead);

        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Take(request.Take)
            .Select(n => new NotificationItem(
                n.Id, n.Title, n.Message, n.Type.ToString(),
                n.Module, n.ActionUrl, n.IsRead,
                n.CreatedAt, n.ReadAt))
            .ToListAsync(ct);

        return Result<List<NotificationItem>>.Success(items);
    }
}
