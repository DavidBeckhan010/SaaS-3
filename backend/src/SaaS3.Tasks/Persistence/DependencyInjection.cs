using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SaaS3.Tasks.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddTasksPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TasksDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default"),
                b => b.MigrationsAssembly(typeof(TasksDbContext).Assembly.FullName)));

        return services;
    }
}
