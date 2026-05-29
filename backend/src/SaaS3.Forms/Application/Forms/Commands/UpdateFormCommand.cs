using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Forms.Application.Forms.Commands;

public sealed record UpdateFormCommand(Guid Id, string Name, string? Description)
    : ICommand<Result<FormResponse>>;

public sealed class UpdateFormValidator : AbstractValidator<UpdateFormCommand>
{
    public UpdateFormValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
