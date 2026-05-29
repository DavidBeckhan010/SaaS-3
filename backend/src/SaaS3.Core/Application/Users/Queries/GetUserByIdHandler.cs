using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Users.Queries;

public sealed class GetUserByIdHandler : IQueryHandler<GetUserByIdQuery, Result<UserDetailResponse>>
{
    private readonly CoreDbContext _context;

    public GetUserByIdHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserDetailResponse>> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var user = await _context.Users
            .Include(u => u.Department)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == request.Id, ct);

        if (user is null)
            return Result<UserDetailResponse>.Failure(Error.NotFound("User"));

        return Result<UserDetailResponse>.Success(new UserDetailResponse(
            user.Id, user.Name, user.Email, user.Phone, user.AvatarUrl,
            user.DepartmentId, user.Department?.Name,
            user.RoleId, user.Role?.Name,
            user.IsActive, user.CreatedAt, user.UpdatedAt));
    }
}
