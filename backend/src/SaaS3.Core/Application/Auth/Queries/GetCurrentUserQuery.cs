using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Auth.Queries;

public sealed record GetCurrentUserQuery(Guid UserId) : IQuery<Result<UserProfileResponse>>;

public sealed record UserProfileResponse(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    string? AvatarUrl,
    string? Role,
    string? Department,
    bool IsActive,
    DateTime CreatedAt
);
