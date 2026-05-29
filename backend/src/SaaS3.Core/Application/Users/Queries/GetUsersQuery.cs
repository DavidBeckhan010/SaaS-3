using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Users.Queries;

public sealed record GetUsersQuery(string? Search, Guid? DepartmentId, bool? IsActive, int Page = 1, int PageSize = 10)
    : IQuery<Result<PagedResult<UserListItem>>>;

public sealed record UserListItem(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    string? Department,
    string? Role,
    bool IsActive,
    DateTime CreatedAt
);
