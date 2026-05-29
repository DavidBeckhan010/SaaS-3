using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SaaS3.Notifications.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationsPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<NotificationsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default"),
                b => b.MigrationsAssembly(typeof(NotificationsDbContext).Assembly.FullName)));

        return services;
    }
}
