using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Departments.Commands;

public sealed record CreateDepartmentCommand(
    string Name,
    string? Description,
    Guid? ParentId,
    Guid? ManagerId
) : ICommand<Result<DepartmentResponse>>;

public sealed class CreateDepartmentValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed record DepartmentResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    string? Parent,
    string? Manager,
    int UserCount
);
