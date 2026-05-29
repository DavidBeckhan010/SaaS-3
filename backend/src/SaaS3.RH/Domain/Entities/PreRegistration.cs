using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Enums;

namespace SaaS3.RH.Domain.Entities;

public class PreRegistration : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Document { get; set; }
    public string? Phone { get; set; }
    public string? Data { get; set; }
    public PreRegistrationStatus Status { get; set; } = PreRegistrationStatus.Pending;
    public string Source { get; set; } = "public";

    public Guid? FormSubmissionId { get; set; }
    public Guid? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }

    public Guid? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}
