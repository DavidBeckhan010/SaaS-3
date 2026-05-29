namespace SaaS3.Notifications.Infrastructure;

public interface INotificationSender
{
    Task SendToUserAsync(Guid userId, object notification, CancellationToken ct = default);
    Task SendToAllAsync(object notification, CancellationToken ct = default);
}
