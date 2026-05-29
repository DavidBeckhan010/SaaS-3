using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Users.Commands;

public sealed class UpdateUserHandler : ICommandHandler<UpdateUserCommand, Result<UserResponse>>
{
    private readonly CoreDbContext _context;

    public UpdateUserHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserResponse>> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == request.Id, ct);

        if (user is null)
            return Result<UserResponse>.Failure(Error.NotFound("User"));

        user.Name = request.Name;
        user.Phone = request.Phone;
        user.DepartmentId = request.DepartmentId;
        user.RoleId = request.RoleId;
        user.IsActive = request.IsActive;

        await _context.SaveChangesAsync(ct);

        return Result<UserResponse>.Success(new UserResponse(
            user.Id, user.Name, user.Email, user.IsActive,
            user.Department?.Name, user.Role?.Name, user.CreatedAt));
    }
}
