using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.RH.Application.Onboarding.Commands;

public sealed record AddOnboardingStepCommand(
    Guid TemplateId, string Title, string? Description,
    int Order, Guid? AssignedTo, bool Required, int? DaysToComplete
) : ICommand<Result<StepResponse>>;

public sealed class AddOnboardingStepValidator : AbstractValidator<AddOnboardingStepCommand>
{
    public AddOnboardingStepValidator()
    {
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
    }
}

public sealed record StepResponse(Guid Id, string Title, int Order, bool Required);
