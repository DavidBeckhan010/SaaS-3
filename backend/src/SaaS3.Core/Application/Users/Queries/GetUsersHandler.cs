using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Users.Queries;

public sealed class GetUsersHandler : IQueryHandler<GetUsersQuery, Result<PagedResult<UserListItem>>>
{
    private readonly CoreDbContext _context;

    public GetUsersHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedResult<UserListItem>>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        var query = _context.Users
            .Include(u => u.Department)
            .Include(u => u.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(u => u.Name.Contains(request.Search) || u.Email.Contains(request.Search));

        if (request.DepartmentId.HasValue)
            query = query.Where(u => u.DepartmentId == request.DepartmentId);

        if (request.IsActive.HasValue)
            query = query.Where(u => u.IsActive == request.IsActive);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(u => u.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserListItem(
                u.Id, u.Name, u.Email, u.Phone,
                u.Department!.Name, u.Role!.Name,
                u.IsActive, u.CreatedAt))
            .ToListAsync(ct);

        return Result<PagedResult<UserListItem>>.Success(new PagedResult<UserListItem>(items, total, request.Page, request.PageSize));
    }
}
