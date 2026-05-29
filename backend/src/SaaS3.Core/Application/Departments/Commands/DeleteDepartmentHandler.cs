using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;

namespace SaaS3.Core.Application.Departments.Commands;

public sealed class DeleteDepartmentHandler : ICommandHandler<DeleteDepartmentCommand, Result<bool>>
{
    private readonly CoreDbContext _context;

    public DeleteDepartmentHandler(CoreDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteDepartmentCommand request, CancellationToken ct)
    {
        var dept = await _context.Departments
            .Include(d => d.Children)
            .FirstOrDefaultAsync(d => d.Id == request.Id, ct);

        if (dept is null)
            return Result<bool>.Failure(Error.NotFound("Department"));

        if (dept.Children.Count != 0)
            return Result<bool>.Failure(Error.Validation("Cannot delete department with sub-departments"));

        _context.Departments.Remove(dept);
        await _context.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
