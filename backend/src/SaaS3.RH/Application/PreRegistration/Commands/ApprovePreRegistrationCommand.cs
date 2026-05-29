using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.RH.Application.PreRegistration.Commands;

public sealed record ApprovePreRegistrationCommand(
    Guid Id, Guid ApprovedBy, string? EmployeeType, Guid? DepartmentId, DateTime? HireDate
) : ICommand<Result<PreRegistrationResponse>>;

public sealed class ApprovePreRegistrationValidator : AbstractValidator<ApprovePreRegistrationCommand>
{
    public ApprovePreRegistrationValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ApprovedBy).NotEmpty();
    }
}
