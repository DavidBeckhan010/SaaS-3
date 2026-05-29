using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Departments.Commands;

public sealed record UpdateDepartmentCommand(
    Guid Id,
    string Name,
    string? Description,
    Guid? ParentId,
    Guid? ManagerId
) : ICommand<Result<DepartmentResponse>>;

public sealed class UpdateDepartmentValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
