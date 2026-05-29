using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;

namespace SaaS3.Purchasing.Domain.Entities;

public class PurchaseApprovalStep : BaseEntity
{
    public Guid PurchaseRequestId { get; set; }
    public PurchaseRequest PurchaseRequest { get; set; } = null!;
    public int Level { get; set; }
    public int Order { get; set; }
    public Guid ApproverUserId { get; set; }
    public ApprovalStepStatus Status { get; set; } = ApprovalStepStatus.Pending;
    public string? Comments { get; set; }
    public DateTime? ApprovedAt { get; set; }
}
