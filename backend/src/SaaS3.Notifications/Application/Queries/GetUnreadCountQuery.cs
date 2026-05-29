using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Notifications.Persistence;

namespace SaaS3.Notifications.Application.Queries;

public sealed record GetUnreadCountQuery(Guid UserId) : IQuery<Result<int>>;

public sealed class GetUnreadCountHandler
    : IRequestHandler<GetUnreadCountQuery, Result<int>>
{
    private readonly NotificationsDbContext _context;

    public GetUnreadCountHandler(NotificationsDbContext context) => _context = context;

    public async Task<Result<int>> Handle(GetUnreadCountQuery request, CancellationToken ct)
    {
        var count = await _context.Notifications
            .CountAsync(n => n.UserId == request.UserId && !n.IsRead, ct);

        return Result<int>.Success(count);
    }
}
