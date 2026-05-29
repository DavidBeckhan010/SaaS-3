using Microsoft.AspNetCore.SignalR;
using SaaS3.Notifications.Presentation.Hubs;

namespace SaaS3.Notifications.Infrastructure;

public class SignalRNotificationSender : INotificationSender
{
    private readonly IHubContext<NotificationsHub> _hubContext;

    public SignalRNotificationSender(IHubContext<NotificationsHub> hubContext)
        => _hubContext = hubContext;

    public async Task SendToUserAsync(Guid userId, object notification, CancellationToken ct = default)
        => await _hubContext.Clients.User(userId.ToString())
            .SendAsync("ReceiveNotification", notification, ct);

    public async Task SendToAllAsync(object notification, CancellationToken ct = default)
        => await _hubContext.Clients.All
            .SendAsync("ReceiveNotification", notification, ct);
}
