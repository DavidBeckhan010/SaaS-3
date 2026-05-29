using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Roles.Commands;

public sealed record CreateRoleCommand(string Name, string? Description) : ICommand<Result<RoleResponse>>;

public sealed class CreateRoleValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public sealed record RoleResponse(Guid Id, string Name, string Slug, string? Description);
