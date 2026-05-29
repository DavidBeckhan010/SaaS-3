using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Entities;
using SaaS3.RH.Domain.Enums;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.PreRegistration.Commands;

public sealed class ApprovePreRegistrationHandler : ICommandHandler<ApprovePreRegistrationCommand, Result<PreRegistrationResponse>>
{
    private readonly RHDbContext _context;

    public ApprovePreRegistrationHandler(RHDbContext context) => _context = context;

    public async Task<Result<PreRegistrationResponse>> Handle(ApprovePreRegistrationCommand request, CancellationToken ct)
    {
        var preReg = await _context.PreRegistrations
            .FirstOrDefaultAsync(p => p.Id == request.Id, ct);

        if (preReg is null)
            return Result<PreRegistrationResponse>.Failure(Error.NotFound("PreRegistration"));

        if (preReg.Status != PreRegistrationStatus.Pending)
            return Result<PreRegistrationResponse>.Failure(Error.Validation("Pre-registration already processed"));

        var type = request.EmployeeType is not null
            ? Enum.Parse<EmployeeType>(request.EmployeeType, true)
            : EmployeeType.Employee;

        var employee = new Employee
        {
            Name = preReg.Name,
            Email = preReg.Email,
            Document = preReg.Document,
            Phone = preReg.Phone,
            Type = type,
            Status = EmployeeStatus.Active,
            DepartmentId = request.DepartmentId,
            HireDate = request.HireDate ?? DateTime.UtcNow,
            PreRegistrationId = preReg.Id,
        };

        preReg.Status = PreRegistrationStatus.Approved;
        preReg.ApprovedBy = request.ApprovedBy;
        preReg.ApprovedAt = DateTime.UtcNow;
        preReg.Employee = employee;

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync(ct);

        return Result<PreRegistrationResponse>.Success(new PreRegistrationResponse(
            preReg.Id, preReg.Name, preReg.Email,
            preReg.Status.ToString(), preReg.Source, preReg.CreatedAt));
    }
}
