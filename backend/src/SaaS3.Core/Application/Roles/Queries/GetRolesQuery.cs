using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Roles.Queries;

public sealed record GetRolesQuery : IQuery<Result<List<RoleListItem>>>;

public sealed record RoleListItem(Guid Id, string Name, string Slug, string? Description, int UserCount);
