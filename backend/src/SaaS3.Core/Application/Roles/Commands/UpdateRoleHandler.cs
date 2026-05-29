using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Roles.Commands;

public sealed class UpdateRoleHandler : ICommandHandler<UpdateRoleCommand, Result<RoleResponse>>
{
    private readonly CoreDbContext _context;

    public UpdateRoleHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<RoleResponse>> Handle(UpdateRoleCommand request, CancellationToken ct)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (role is null)
            return Result<RoleResponse>.Failure(Error.NotFound("Role"));

        role.Name = request.Name;
        role.Slug = request.Name.ToLowerInvariant().Replace(" ", "-");
        role.Description = request.Description;

        await _context.SaveChangesAsync(ct);

        return Result<RoleResponse>.Success(new RoleResponse(role.Id, role.Name, role.Slug, role.Description));
    }
}
