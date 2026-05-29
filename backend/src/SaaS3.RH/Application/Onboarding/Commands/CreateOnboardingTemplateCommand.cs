using FluentValidation;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.RH.Application.Onboarding.Commands;

public sealed record CreateOnboardingTemplateCommand(
    string Name, string? Description, Guid? DepartmentId
) : ICommand<Result<TemplateResponse>>;

public sealed class CreateOnboardingTemplateValidator : AbstractValidator<CreateOnboardingTemplateCommand>
{
    public CreateOnboardingTemplateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed record TemplateResponse(Guid Id, string Name, string? Description, int StepCount);
