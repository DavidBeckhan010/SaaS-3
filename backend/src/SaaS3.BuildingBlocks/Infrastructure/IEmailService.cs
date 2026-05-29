namespace SaaS3.BuildingBlocks.Infrastructure;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
    Task SendWithTemplateAsync(string to, string templateName, object model, CancellationToken ct = default);
}
