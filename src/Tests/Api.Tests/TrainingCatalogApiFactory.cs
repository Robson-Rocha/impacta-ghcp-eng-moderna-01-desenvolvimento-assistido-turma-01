using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using TrainingCatalog.Infrastructure;

namespace TrainingCatalog.Api.Tests;

public sealed class TrainingCatalogApiFactory : WebApplicationFactory<Program>
{
    private readonly bool deleteDatabaseOnDispose;
    private readonly string databasePath;

    public TrainingCatalogApiFactory(string? databasePath = null, bool deleteDatabaseOnDispose = true)
    {
        this.databasePath = databasePath ?? Path.Combine(
            Path.GetTempPath(),
            $"training-catalog-tests-{Guid.NewGuid():N}.db");
        this.deleteDatabaseOnDispose = deleteDatabaseOnDispose;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<TrainingCatalogDbContext>>();
            services.RemoveAll<TrainingCatalogDbContext>();
            services.AddDbContext<TrainingCatalogDbContext>(options =>
                options.UseSqlite($"Data Source={databasePath}"));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TrainingCatalogDbContext>();
        dbContext.Database.EnsureCreated();

        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!deleteDatabaseOnDispose)
        {
            return;
        }

        File.Delete(databasePath);
        File.Delete($"{databasePath}-shm");
        File.Delete($"{databasePath}-wal");
    }
}