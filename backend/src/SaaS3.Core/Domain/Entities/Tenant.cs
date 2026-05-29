using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Domain.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Settings { get; set; }
    public bool IsActive { get; set; } = true;
}
