using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Departments.Queries;

public sealed record GetDepartmentByIdQuery(Guid Id) : IQuery<Result<DepartmentDetailResponse>>;

public sealed record DepartmentDetailResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    Guid? ParentId,
    string? ParentName,
    Guid? ManagerId,
    string? ManagerName,
    int UserCount,
    int ChildrenCount
);
