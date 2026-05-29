using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.RH.Domain.Entities;

public class OnboardingTemplate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? DepartmentId { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<OnboardingStep> Steps { get; set; } = [];
}
