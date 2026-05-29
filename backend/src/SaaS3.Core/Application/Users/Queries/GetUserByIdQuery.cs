using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Users.Queries;

public sealed record GetUserByIdQuery(Guid Id) : IQuery<Result<UserDetailResponse>>;

public sealed record UserDetailResponse(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    string? AvatarUrl,
    Guid? DepartmentId,
    string? DepartmentName,
    Guid? RoleId,
    string? RoleName,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
