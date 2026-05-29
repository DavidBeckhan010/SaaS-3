using MediatR;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Entities;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Onboarding.Commands;

public sealed class CreateOnboardingTemplateHandler : ICommandHandler<CreateOnboardingTemplateCommand, Result<TemplateResponse>>
{
    private readonly RHDbContext _context;

    public CreateOnboardingTemplateHandler(RHDbContext context)
    {
        _context = context;
    }

    public async Task<Result<TemplateResponse>> Handle(CreateOnboardingTemplateCommand request, CancellationToken ct)
    {
        var template = new OnboardingTemplate
        {
            Name = request.Name,
            Description = request.Description,
            DepartmentId = request.DepartmentId,
        };

        _context.OnboardingTemplates.Add(template);
        await _context.SaveChangesAsync(ct);

        return Result<TemplateResponse>.Success(new TemplateResponse(template.Id, template.Name, template.Description, 0));
    }
}
