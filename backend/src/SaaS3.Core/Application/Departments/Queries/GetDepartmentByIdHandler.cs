using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Departments.Queries;

public sealed class GetDepartmentByIdHandler : IQueryHandler<GetDepartmentByIdQuery, Result<DepartmentDetailResponse>>
{
    private readonly CoreDbContext _context;

    public GetDepartmentByIdHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DepartmentDetailResponse>> Handle(GetDepartmentByIdQuery request, CancellationToken ct)
    {
        var dept = await _context.Departments
            .Include(d => d.Parent)
            .Include(d => d.Manager)
            .Include(d => d.Children)
            .FirstOrDefaultAsync(d => d.Id == request.Id, ct);

        if (dept is null)
            return Result<DepartmentDetailResponse>.Failure(Error.NotFound("Department"));

        return Result<DepartmentDetailResponse>.Success(new DepartmentDetailResponse(
            dept.Id, dept.Name, dept.Slug, dept.Description,
            dept.ParentId, dept.Parent?.Name,
            dept.ManagerId, dept.Manager?.Name,
            dept.Users.Count, dept.Children.Count));
    }
}
