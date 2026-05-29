using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Roles.Commands;

public sealed class DeleteRoleHandler : ICommandHandler<DeleteRoleCommand, Result<bool>>
{
    private readonly CoreDbContext _context;

    public DeleteRoleHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteRoleCommand request, CancellationToken ct)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (role is null)
            return Result<bool>.Failure(Error.NotFound("Role"));

        if (role.IsSystem)
            return Result<bool>.Failure(Error.Validation("Cannot delete system roles"));

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
