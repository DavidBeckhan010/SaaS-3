using SaaS3.BuildingBlocks.Domain;
using SaaS3.Notifications.Domain.Enums;

namespace SaaS3.Notifications.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; } = NotificationType.Info;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public string? Module { get; set; }
    public string? ActionUrl { get; set; }
}
