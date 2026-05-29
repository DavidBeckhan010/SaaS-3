using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;
using SaaS3.RH.Domain.Enums;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Employees.Commands;

public sealed class UpdateEmployeeHandler : ICommandHandler<UpdateEmployeeCommand, Result<EmployeeResponse>>
{
    private readonly RHDbContext _context;

    public UpdateEmployeeHandler(RHDbContext context)
    {
        _context = context;
    }

    public async Task<Result<EmployeeResponse>> Handle(UpdateEmployeeCommand request, CancellationToken ct)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == request.Id, ct);

        if (employee is null)
            return Result<EmployeeResponse>.Failure(Error.NotFound("Employee"));

        var status = Enum.Parse<EmployeeStatus>(request.Status, true);
        var dept = request.DepartmentId is not null
            ? await _context.Set<Core.Domain.Entities.Department>().FindAsync([request.DepartmentId], ct)
            : null;

        employee.Name = request.Name;
        employee.Document = request.Document;
        employee.Phone = request.Phone;
        employee.BirthDate = request.BirthDate;
        employee.Status = status;
        employee.DepartmentId = request.DepartmentId;
        employee.ManagerId = request.ManagerId;
        employee.TerminationDate = request.TerminationDate;

        await _context.SaveChangesAsync(ct);

        return Result<EmployeeResponse>.Success(new EmployeeResponse(
            employee.Id, employee.Name, employee.Email,
            employee.Document, employee.Phone,
            employee.Type.ToString(), status.ToString(),
            dept?.Name, employee.HireDate, employee.CreatedAt));
    }
}
