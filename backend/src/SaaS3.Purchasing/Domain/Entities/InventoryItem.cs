using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Purchasing.Domain.Entities;

public class InventoryItem : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public PurchaseCategory? Category { get; set; }
    public int Quantity { get; set; }
    public int MinimumStock { get; set; }
    public string? Location { get; set; }
    public string Unit { get; set; } = "un";
}
