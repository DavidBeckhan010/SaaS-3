using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SaaS3.Purchasing.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPurchasingPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PurchasingDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default"),
                b => b.MigrationsAssembly(typeof(PurchasingDbContext).Assembly.FullName)));
        return services;
    }
}
