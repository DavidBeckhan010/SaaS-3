using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Roles.Queries;

public sealed class GetRolesHandler : IQueryHandler<GetRolesQuery, Result<List<RoleListItem>>>
{
    private readonly CoreDbContext _context;

    public GetRolesHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<RoleListItem>>> Handle(GetRolesQuery request, CancellationToken ct)
    {
        var roles = await _context.Roles
            .Select(r => new RoleListItem(
                r.Id, r.Name, r.Slug, r.Description, r.Users.Count))
            .OrderBy(r => r.Name)
            .ToListAsync(ct);

        return Result<List<RoleListItem>>.Success(roles);
    }
}
