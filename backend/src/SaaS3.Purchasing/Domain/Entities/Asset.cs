using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;

namespace SaaS3.Purchasing.Domain.Entities;

public class Asset : BaseEntity
{
    public string AssetTag { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public AssetCategory? Category { get; set; }
    public string? SerialNumber { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public decimal? PurchaseValue { get; set; }
    public AssetStatus Status { get; set; } = AssetStatus.Available;
    public Guid? AssignedToUserId { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? Location { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
}
