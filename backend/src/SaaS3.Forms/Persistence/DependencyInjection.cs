using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SaaS3.Forms.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddFormsPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FormsDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default"),
                b => b.MigrationsAssembly(typeof(FormsDbContext).Assembly.FullName)));

        return services;
    }
}
