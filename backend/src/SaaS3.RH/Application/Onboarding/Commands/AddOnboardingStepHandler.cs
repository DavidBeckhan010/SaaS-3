using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Entities;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Onboarding.Commands;

public sealed class AddOnboardingStepHandler : ICommandHandler<AddOnboardingStepCommand, Result<StepResponse>>
{
    private readonly RHDbContext _context;

    public AddOnboardingStepHandler(RHDbContext context) => _context = context;

    public async Task<Result<StepResponse>> Handle(AddOnboardingStepCommand request, CancellationToken ct)
    {
        var template = await _context.OnboardingTemplates.AnyAsync(t => t.Id == request.TemplateId, ct);
        if (!template)
            return Result<StepResponse>.Failure(Error.NotFound("Template"));

        var step = new OnboardingStep
        {
            TemplateId = request.TemplateId,
            Title = request.Title,
            Description = request.Description,
            Order = request.Order,
            AssignedTo = request.AssignedTo,
            Required = request.Required,
            DaysToComplete = request.DaysToComplete,
        };

        _context.OnboardingSteps.Add(step);
        await _context.SaveChangesAsync(ct);

        return Result<StepResponse>.Success(new StepResponse(step.Id, step.Title, step.Order, step.Required));
    }
}
