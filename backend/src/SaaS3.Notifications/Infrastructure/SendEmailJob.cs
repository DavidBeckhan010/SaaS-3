using SaaS3.BuildingBlocks.Infrastructure;

namespace SaaS3.Notifications.Infrastructure;

public class SendEmailJob
{
    private readonly IEmailService _emailService;

    public SendEmailJob(IEmailService emailService) => _emailService = emailService;

    public async Task Execute(string to, string subject, string body)
        => await _emailService.SendAsync(to, subject, body);
}
