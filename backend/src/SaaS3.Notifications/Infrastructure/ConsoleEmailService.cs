using Microsoft.Extensions.Logging;
using SaaS3.BuildingBlocks.Infrastructure;

namespace SaaS3.Notifications.Infrastructure;

public class ConsoleEmailService : SaaS3.BuildingBlocks.Infrastructure.IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;

    public ConsoleEmailService(ILogger<ConsoleEmailService> logger) => _logger = logger;

    public Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        _logger.LogInformation("Email sent to {To}: {Subject}\n{Body}", to, subject, body);
        return Task.CompletedTask;
    }

    public Task SendWithTemplateAsync(string to, string templateName, object model, CancellationToken ct = default)
    {
        _logger.LogInformation("Template email to {To}: template={Template}", to, templateName);
        return Task.CompletedTask;
    }
}
