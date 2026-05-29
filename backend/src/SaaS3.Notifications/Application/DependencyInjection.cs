using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SaaS3.BuildingBlocks.Application.Behaviors;
using SaaS3.Notifications.Infrastructure;

namespace SaaS3.Notifications.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationsApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<INotificationSender, SignalRNotificationSender>();

        return services;
    }
}
