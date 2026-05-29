using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Departments.Commands;

public sealed class UpdateDepartmentHandler : ICommandHandler<UpdateDepartmentCommand, Result<DepartmentResponse>>
{
    private readonly CoreDbContext _context;

    public UpdateDepartmentHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DepartmentResponse>> Handle(UpdateDepartmentCommand request, CancellationToken ct)
    {
        var dept = await _context.Departments
            .Include(d => d.Parent)
            .Include(d => d.Manager)
            .FirstOrDefaultAsync(d => d.Id == request.Id, ct);

        if (dept is null)
            return Result<DepartmentResponse>.Failure(Error.NotFound("Department"));

        dept.Name = request.Name;
        dept.Slug = request.Name.ToLowerInvariant().Replace(" ", "-");
        dept.Description = request.Description;
        dept.ParentId = request.ParentId;
        dept.ManagerId = request.ManagerId;

        await _context.SaveChangesAsync(ct);

        return Result<DepartmentResponse>.Success(new DepartmentResponse(
            dept.Id, dept.Name, dept.Slug, dept.Description,
            dept.Parent?.Name, dept.Manager?.Name, dept.Users.Count));
    }
}
