using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace TrainingCatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTrainingCatalogPersistence(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<TrainingCatalogDbContext>(options =>
            options.UseSqlite(connectionString));

        return services;
    }
}
