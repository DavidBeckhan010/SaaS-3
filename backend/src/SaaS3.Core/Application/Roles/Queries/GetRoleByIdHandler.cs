using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Roles.Queries;

public sealed class GetRoleByIdHandler : IQueryHandler<GetRoleByIdQuery, Result<RoleDetailResponse>>
{
    private readonly CoreDbContext _context;

    public GetRoleByIdHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<RoleDetailResponse>> Handle(GetRoleByIdQuery request, CancellationToken ct)
    {
        var role = await _context.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (role is null)
            return Result<RoleDetailResponse>.Failure(Error.NotFound("Role"));

        return Result<RoleDetailResponse>.Success(new RoleDetailResponse(
            role.Id, role.Name, role.Slug, role.Description,
            role.IsSystem, role.Users.Count,
            role.RolePermissions.Select(rp => rp.Permission).ToList()));
    }
}
