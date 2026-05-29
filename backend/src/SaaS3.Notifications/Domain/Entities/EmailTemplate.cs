using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Notifications.Domain.Entities;

public class EmailTemplate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? Module { get; set; }
}
