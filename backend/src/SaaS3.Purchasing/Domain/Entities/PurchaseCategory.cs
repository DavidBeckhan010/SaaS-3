using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Purchasing.Domain.Entities;

public class PurchaseCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
}
