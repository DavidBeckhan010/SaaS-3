using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Employees.Commands;

public sealed class DeleteEmployeeHandler : ICommandHandler<DeleteEmployeeCommand, Result<bool>>
{
    private readonly RHDbContext _context;

    public DeleteEmployeeHandler(RHDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(DeleteEmployeeCommand request, CancellationToken ct)
    {
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == request.Id, ct);

        if (employee is null)
            return Result<bool>.Failure(Error.NotFound("Employee"));

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
