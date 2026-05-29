using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Auth.Queries;

public sealed class GetCurrentUserHandler : IQueryHandler<GetCurrentUserQuery, Result<UserProfileResponse>>
{
    private readonly CoreDbContext _context;

    public GetCurrentUserHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<UserProfileResponse>> Handle(GetCurrentUserQuery request, CancellationToken ct)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .Include(u => u.Department)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, ct);

        if (user is null)
            return Result<UserProfileResponse>.Failure(Error.NotFound("User"));

        return Result<UserProfileResponse>.Success(new UserProfileResponse(
            user.Id, user.Name, user.Email, user.Phone,
            user.AvatarUrl, user.Role?.Name, user.Department?.Name,
            user.IsActive, user.CreatedAt));
    }
}
