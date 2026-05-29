namespace SaaS3.Purchasing.Domain.Enums;

public enum PurchaseRequestStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Rejected = 4,
    InProgress = 5,
    Purchased = 6,
    Delivered = 7,
    Cancelled = 8
}
