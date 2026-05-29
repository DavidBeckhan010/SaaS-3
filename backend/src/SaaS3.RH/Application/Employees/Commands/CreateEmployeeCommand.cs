using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Enums;

namespace SaaS3.RH.Application.Employees.Commands;

public sealed record CreateEmployeeCommand(
    string Name,
    string Email,
    string? Document,
    string? Phone,
    DateTime? BirthDate,
    string Type,
    Guid? DepartmentId,
    Guid? ManagerId,
    DateTime? HireDate
) : ICommand<Result<EmployeeResponse>>;

public sealed class CreateEmployeeValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Type).NotEmpty();
    }
}

public sealed record EmployeeResponse(
    Guid Id,
    string Name,
    string Email,
    string? Document,
    string? Phone,
    string Type,
    string Status,
    string? Department,
    DateTime? HireDate,
    DateTime CreatedAt
);
