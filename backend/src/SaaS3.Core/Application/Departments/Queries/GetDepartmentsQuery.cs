using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

public sealed record GetDepartmentsQuery : IQuery<Result<List<DepartmentHierarchyItem>>>;

public sealed record DepartmentHierarchyItem(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    Guid? ParentId,
    string? ManagerName,
    int UserCount,
    List<DepartmentHierarchyItem> Children
);
