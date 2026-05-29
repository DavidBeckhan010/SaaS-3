using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Users.Commands;

public sealed record CreateUserCommand(
    string Name,
    string Email,
    string Password,
    string? Phone,
    Guid? DepartmentId,
    Guid? RoleId
) : ICommand<Result<UserResponse>>;

public sealed class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}

public sealed record UserResponse(
    Guid Id,
    string Name,
    string Email,
    bool IsActive,
    string? Department,
    string? Role,
    DateTime CreatedAt
);
