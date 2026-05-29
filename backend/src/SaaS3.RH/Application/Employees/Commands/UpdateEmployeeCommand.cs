using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.RH.Application.Employees.Commands;

public sealed record UpdateEmployeeCommand(
    Guid Id,
    string Name,
    string? Document,
    string? Phone,
    DateTime? BirthDate,
    string Status,
    Guid? DepartmentId,
    Guid? ManagerId,
    DateTime? TerminationDate
) : ICommand<Result<EmployeeResponse>>;

public sealed class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Status).NotEmpty();
    }
}
