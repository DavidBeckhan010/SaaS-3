using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Domain.Entities;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Departments.Commands;

public sealed class CreateDepartmentHandler : ICommandHandler<CreateDepartmentCommand, Result<DepartmentResponse>>
{
    private readonly CoreDbContext _context;

    public CreateDepartmentHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DepartmentResponse>> Handle(CreateDepartmentCommand request, CancellationToken ct)
    {
        var slug = request.Name.ToLowerInvariant().Replace(" ", "-");

        var existing = await _context.Departments.AnyAsync(d => d.Slug == slug, ct);
        if (existing)
            return Result<DepartmentResponse>.Failure(Error.Conflict("Department already exists"));

        var department = new Department
        {
            Name = request.Name,
            Slug = slug,
            Description = request.Description,
            ParentId = request.ParentId,
            ManagerId = request.ManagerId,
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync(ct);

        var parent = request.ParentId is not null
            ? await _context.Departments.FindAsync([request.ParentId], ct)
            : null;

        var manager = request.ManagerId is not null
            ? await _context.Users.FindAsync([request.ManagerId], ct)
            : null;

        return Result<DepartmentResponse>.Success(new DepartmentResponse(
            department.Id, department.Name, department.Slug,
            department.Description, parent?.Name, manager?.Name, 0));
    }
}
