using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.RH.Application.PreRegistration.Commands;

public sealed record CreatePreRegistrationCommand(
    string Name, string Email, string? Document, string? Phone, string? Data, string Source
) : ICommand<Result<PreRegistrationResponse>>;

public sealed class CreatePreRegistrationValidator : AbstractValidator<CreatePreRegistrationCommand>
{
    public CreatePreRegistrationValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

public sealed record PreRegistrationResponse(
    Guid Id, string Name, string Email, string Status, string Source, DateTime CreatedAt
);
