using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Forms.Application.Forms.Commands;

public sealed record CreateFormCommand(string Name, string? Description, string? Module, bool RequiresAuth)
    : ICommand<Result<FormResponse>>;

public sealed class CreateFormValidator : AbstractValidator<CreateFormCommand>
{
    public CreateFormValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
}

public sealed record FormResponse(
    Guid Id, string Name, string? Description, string? Module,
    int Version, string Status, int FieldCount, DateTime CreatedAt
);
