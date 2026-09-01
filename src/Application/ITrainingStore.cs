namespace TrainingCatalog.Application;

public enum UpdateTrainingResult
{
    Updated,
    NotFound,
    StartDateConflict
}

public interface ITrainingStore
{
    Task<bool> TryAddAsync(Training training, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Training>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Training?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UpdateTrainingResult> UpdateAsync(Training training, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}