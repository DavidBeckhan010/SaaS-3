using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Departments.Queries;

public sealed class GetDepartmentsHandler : IQueryHandler<GetDepartmentsQuery, Result<List<DepartmentHierarchyItem>>>
{
    private readonly CoreDbContext _context;

    public GetDepartmentsHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<DepartmentHierarchyItem>>> Handle(GetDepartmentsQuery request, CancellationToken ct)
    {
        var departments = await _context.Departments
            .Include(d => d.Manager)
            .Include(d => d.Children)
            .OrderBy(d => d.Name)
            .ToListAsync(ct);

        var roots = departments
            .Where(d => d.ParentId is null)
            .Select(d => MapToHierarchy(d, departments))
            .ToList();

        return Result<List<DepartmentHierarchyItem>>.Success(roots);
    }

    private static DepartmentHierarchyItem MapToHierarchy(Domain.Entities.Department dept, List<Domain.Entities.Department> all)
    {
        return new DepartmentHierarchyItem(
            dept.Id, dept.Name, dept.Slug, dept.Description, dept.ParentId,
            dept.Manager?.Name, dept.Users.Count,
            all.Where(c => c.ParentId == dept.Id)
                .Select(c => MapToHierarchy(c, all))
                .ToList());
    }
}
