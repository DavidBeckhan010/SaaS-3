using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.RH.Domain.Entities;

public class OnboardingStep : BaseEntity
{
    public Guid TemplateId { get; set; }
    public OnboardingTemplate Template { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Order { get; set; }
    public Guid? AssignedTo { get; set; }
    public bool Required { get; set; } = true;
    public int? DaysToComplete { get; set; }
}
