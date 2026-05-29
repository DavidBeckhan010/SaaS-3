using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Purchasing.Domain.Entities;

public class PurchaseRequestItem : BaseEntity
{
    public Guid PurchaseRequestId { get; set; }
    public PurchaseRequest PurchaseRequest { get; set; } = null!;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = "un";
    public decimal EstimatedPrice { get; set; }
    public Guid? CategoryId { get; set; }
    public PurchaseCategory? Category { get; set; }
    public string? Notes { get; set; }
}
