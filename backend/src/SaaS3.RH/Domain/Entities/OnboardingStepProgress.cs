using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Enums;

namespace SaaS3.RH.Domain.Entities;

public class OnboardingStepProgress : BaseEntity
{
    public Guid AssignmentId { get; set; }
    public OnboardingAssignment Assignment { get; set; } = null!;

    public Guid StepId { get; set; }

    public OnboardingStatus Status { get; set; } = OnboardingStatus.NotStarted;
    public DateTime? CompletedAt { get; set; }
    public Guid? CompletedBy { get; set; }
    public string? Notes { get; set; }
}
