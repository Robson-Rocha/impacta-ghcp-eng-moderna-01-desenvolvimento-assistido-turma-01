using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TrainingCatalog.Application;

namespace TrainingCatalog.Infrastructure;

public sealed class EfTrainingStore(TrainingCatalogDbContext dbContext) : ITrainingStore
{
    public async Task<bool> TryAddAsync(Training training, CancellationToken cancellationToken = default)
    {
        dbContext.Trainings.Add(ToEntity(training));

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return false;
        }
    }

    public async Task<IReadOnlyCollection<Training>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Trainings
            .AsNoTracking()
            .Select(entity => ToTraining(entity))
            .ToArrayAsync(cancellationToken);
    }

    public async Task<Training?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Trainings
            .AsNoTracking()
            .SingleOrDefaultAsync(training => training.Id == id, cancellationToken);

        return entity is null ? null : ToTraining(entity);
    }

    public async Task<UpdateTrainingResult> UpdateAsync(
        Training training,
        CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Trainings
            .SingleOrDefaultAsync(existing => existing.Id == training.Id, cancellationToken);

        if (entity is null)
        {
            return UpdateTrainingResult.NotFound;
        }

        entity.Title = training.Title;
        entity.Description = training.Description;
        entity.StartDate = training.StartDate;
        entity.DurationHours = training.DurationHours;

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return UpdateTrainingResult.Updated;
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return UpdateTrainingResult.StartDateConflict;
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Trainings
            .SingleOrDefaultAsync(training => training.Id == id, cancellationToken);

        if (entity is null)
        {
            return false;
        }

        dbContext.Trainings.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static TrainingEntity ToEntity(Training training) => new()
    {
        Id = training.Id,
        Title = training.Title,
        Description = training.Description,
        StartDate = training.StartDate,
        DurationHours = training.DurationHours
    };

    private static Training ToTraining(TrainingEntity entity) => new(
        entity.Id,
        entity.Title,
        entity.Description,
        entity.StartDate,
        entity.DurationHours);

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 };
}