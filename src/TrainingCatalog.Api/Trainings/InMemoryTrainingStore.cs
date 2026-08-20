using TrainingCatalog.Domain;

namespace TrainingCatalog.Api.Trainings;

public class InMemoryTrainingStore : ITrainingStore
{
    private readonly List<Training> _trainings = [];
    private readonly object _lock = new();

    public void Add(Training training)
    {
        lock (_lock)
        {
            _trainings.Add(training);
        }
    }

    public bool ExistsByStartDate(DateOnly startDate)
    {
        lock (_lock)
        {
            return _trainings.Any(x => x.StartDate == startDate);
        }
    }

    public IReadOnlyCollection<Training> GetAll()
    {
        lock (_lock)
        {
            return _trainings.ToArray();
        }
    }

    public Training? GetById(Guid id)
    {
        lock (_lock)
        {
            return _trainings.FirstOrDefault(x => x.Id == id);
        }
    }
}
