using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Onboarding.Queries;

public sealed record GetOnboardingTemplatesQuery : IQuery<Result<List<TemplateListItem>>>;

public sealed record TemplateListItem(Guid Id, string Name, string? Description, int StepCount, bool IsActive);

public sealed class GetOnboardingTemplatesHandler : IRequestHandler<GetOnboardingTemplatesQuery, Result<List<TemplateListItem>>>
{
    private readonly RHDbContext _context;

    public GetOnboardingTemplatesHandler(RHDbContext context) => _context = context;

    public async Task<Result<List<TemplateListItem>>> Handle(GetOnboardingTemplatesQuery request, CancellationToken ct)
    {
        var templates = await _context.OnboardingTemplates
            .Select(t => new TemplateListItem(t.Id, t.Name, t.Description, t.Steps.Count, t.IsActive))
            .OrderBy(t => t.Name)
            .ToListAsync(ct);

        return Result<List<TemplateListItem>>.Success(templates);
    }
}
