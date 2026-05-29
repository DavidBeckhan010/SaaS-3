using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;

namespace SaaS3.Purchasing.Domain.Entities;

public class PurchaseRequest : AggregateRoot
{
    public string RequestNumber { get; set; } = string.Empty;
    public Guid RequestedByUserId { get; set; }
    public Guid DepartmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public PurchasePriority Priority { get; set; } = PurchasePriority.Medium;
    public PurchaseRequestStatus Status { get; set; } = PurchaseRequestStatus.Draft;
    public decimal TotalEstimatedValue { get; set; }
    public string? Justification { get; set; }
    public DateTime? NeededByDate { get; set; }
    public int CurrentApprovalLevel { get; set; }
    public string? RejectedReason { get; set; }
    public DateTime? CompletedAt { get; set; }

    public ICollection<PurchaseRequestItem> Items { get; set; } = [];
    public ICollection<PurchaseApprovalStep> ApprovalSteps { get; set; } = [];
}
