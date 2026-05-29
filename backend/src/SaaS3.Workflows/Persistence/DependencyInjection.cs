using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SaaS3.Workflows.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddWorkflowsPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<WorkflowsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default"),
                b => b.MigrationsAssembly(typeof(WorkflowsDbContext).Assembly.FullName)));
        return services;
    }
}
