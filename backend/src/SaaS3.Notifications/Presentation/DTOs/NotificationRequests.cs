namespace SaaS3.Notifications.Presentation.DTOs;

public sealed record SendNotificationRequest(
    string Title, string Message, string Type = "Info",
    string? Module = null, string? ActionUrl = null
);
