using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Users.Commands;

public sealed record UpdateUserCommand(
    Guid Id,
    string Name,
    string? Phone,
    Guid? DepartmentId,
    Guid? RoleId,
    bool IsActive
) : ICommand<Result<UserResponse>>;

public sealed class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
