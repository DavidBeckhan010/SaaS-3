using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.ActivityLogs.Queries;

public sealed record GetActivityLogsQuery(string? Module, int Page = 1, int PageSize = 20)
    : IQuery<Result<PagedResult<ActivityLogItem>>>;

public sealed record ActivityLogItem(
    Guid Id,
    Guid? UserId,
    string? UserName,
    string Action,
    string Module,
    string EntityType,
    string EntityId,
    DateTime Timestamp
);

public sealed class GetActivityLogsHandler : IRequestHandler<GetActivityLogsQuery, Result<PagedResult<ActivityLogItem>>>
{
    private readonly CoreDbContext _context;

    public GetActivityLogsHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedResult<ActivityLogItem>>> Handle(GetActivityLogsQuery request, CancellationToken ct)
    {
        var query = _context.AuditLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Module))
            query = query.Where(l => l.Entity == request.Module);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(l => l.Timestamp)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => new ActivityLogItem(
                l.Id, l.UserId,
                _context.Users.Where(u => u.Id == l.UserId).Select(u => u.Name).FirstOrDefault(),
                l.Action, l.Entity, l.Entity, l.EntityId, l.Timestamp))
            .ToListAsync(ct);

        return Result<PagedResult<ActivityLogItem>>.Success(
            new PagedResult<ActivityLogItem>(items, total, request.Page, request.PageSize));
    }
}
