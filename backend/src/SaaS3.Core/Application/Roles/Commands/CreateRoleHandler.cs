using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Domain.Entities;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Roles.Commands;

public sealed class CreateRoleHandler : ICommandHandler<CreateRoleCommand, Result<RoleResponse>>
{
    private readonly CoreDbContext _context;

    public CreateRoleHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<RoleResponse>> Handle(CreateRoleCommand request, CancellationToken ct)
    {
        var slug = request.Name.ToLowerInvariant().Replace(" ", "-");

        var existing = await _context.Roles.AnyAsync(r => r.Slug == slug, ct);
        if (existing)
            return Result<RoleResponse>.Failure(Error.Conflict("Role already exists"));

        var role = new Role
        {
            Name = request.Name,
            Slug = slug,
            Description = request.Description,
        };

        _context.Roles.Add(role);
        await _context.SaveChangesAsync(ct);

        return Result<RoleResponse>.Success(new RoleResponse(role.Id, role.Name, role.Slug, role.Description));
    }
}
