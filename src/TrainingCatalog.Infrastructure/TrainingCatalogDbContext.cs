using Microsoft.EntityFrameworkCore;
using TrainingCatalog.Domain;

namespace TrainingCatalog.Infrastructure;

public class TrainingCatalogDbContext(DbContextOptions<TrainingCatalogDbContext> options) : DbContext(options)
{
    public DbSet<Training> Trainings => Set<Training>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var training = modelBuilder.Entity<Training>();

        training.HasKey(x => x.Id);
        training.Property(x => x.Title).IsRequired();
        training.Property(x => x.Description).IsRequired();
        training.Property(x => x.StartDate).IsRequired();
        training.Property(x => x.DurationHours).IsRequired();
        training.HasIndex(x => x.StartDate).IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}
