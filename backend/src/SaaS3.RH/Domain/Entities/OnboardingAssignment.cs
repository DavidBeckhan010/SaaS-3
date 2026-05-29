using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Enums;

namespace SaaS3.RH.Domain.Entities;

public class OnboardingAssignment : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public Guid TemplateId { get; set; }
    public OnboardingTemplate Template { get; set; } = null!;

    public OnboardingStatus Status { get; set; } = OnboardingStatus.NotStarted;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public ICollection<OnboardingStepProgress> StepProgress { get; set; } = [];
}
