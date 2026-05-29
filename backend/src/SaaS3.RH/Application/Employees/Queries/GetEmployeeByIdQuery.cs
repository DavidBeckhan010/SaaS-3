using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Employees.Queries;

public sealed record GetEmployeeByIdQuery(Guid Id) : IQuery<Result<EmployeeDetailResponse>>;

public sealed record EmployeeDetailResponse(
    Guid Id, string Name, string Email, string? Document,
    string? Phone, DateTime? BirthDate, string Type, string Status,
    Guid? DepartmentId, string? DepartmentName,
    Guid? ManagerId, string? ManagerName,
    DateTime? HireDate, DateTime? TerminationDate,
    DateTime CreatedAt, DateTime? UpdatedAt
);

public sealed class GetEmployeeByIdHandler : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDetailResponse>>
{
    private readonly RHDbContext _context;

    public GetEmployeeByIdHandler(RHDbContext context)
    {
        _context = context;
    }

    public async Task<Result<EmployeeDetailResponse>> Handle(GetEmployeeByIdQuery request, CancellationToken ct)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == request.Id, ct);

        if (employee is null)
            return Result<EmployeeDetailResponse>.Failure(Error.NotFound("Employee"));

        return Result<EmployeeDetailResponse>.Success(new EmployeeDetailResponse(
            employee.Id, employee.Name, employee.Email,
            employee.Document, employee.Phone, employee.BirthDate,
            employee.Type.ToString(), employee.Status.ToString(),
            employee.DepartmentId, null, employee.ManagerId, null,
            employee.HireDate, employee.TerminationDate,
            employee.CreatedAt, employee.UpdatedAt));
    }
}
