using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Roles.Queries;

public sealed record GetRoleByIdQuery(Guid Id) : IQuery<Result<RoleDetailResponse>>;

public sealed record RoleDetailResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    bool IsSystem,
    int UserCount,
    List<string> Permissions
);
