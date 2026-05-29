using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Persistence;
using SaaS3.RH.Domain.Entities;
using SaaS3.RH.Domain.Enums;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Employees.Commands;

public sealed class CreateEmployeeHandler : ICommandHandler<CreateEmployeeCommand, Result<EmployeeResponse>>
{
    private readonly RHDbContext _context;

    public CreateEmployeeHandler(RHDbContext context)
    {
        _context = context;
    }

    public async Task<Result<EmployeeResponse>> Handle(CreateEmployeeCommand request, CancellationToken ct)
    {
        var type = Enum.Parse<EmployeeType>(request.Type, true);
        var dept = request.DepartmentId is not null
            ? await _context.Set<Core.Domain.Entities.Department>().FindAsync([request.DepartmentId], ct)
            : null;

        var employee = new Employee
        {
            Name = request.Name,
            Email = request.Email,
            Document = request.Document,
            Phone = request.Phone,
            BirthDate = request.BirthDate,
            Type = type,
            Status = EmployeeStatus.Active,
            DepartmentId = request.DepartmentId,
            ManagerId = request.ManagerId,
            HireDate = request.HireDate ?? DateTime.UtcNow,
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync(ct);

        return Result<EmployeeResponse>.Success(new EmployeeResponse(
            employee.Id, employee.Name, employee.Email,
            employee.Document, employee.Phone,
            type.ToString(), employee.Status.ToString(),
            dept?.Name, employee.HireDate, employee.CreatedAt));
    }
}
