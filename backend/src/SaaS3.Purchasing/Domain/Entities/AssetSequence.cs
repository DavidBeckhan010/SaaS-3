using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Purchasing.Domain.Entities;

public class AssetSequence : BaseEntity
{
    public int Year { get; set; }
    public int CurrentValue { get; set; }
}
