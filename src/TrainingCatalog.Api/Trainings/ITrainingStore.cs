using TrainingCatalog.Domain;

namespace TrainingCatalog.Api.Trainings;

public interface ITrainingStore
{
    void Add(Training training);
    bool ExistsByStartDate(DateOnly startDate);
    IReadOnlyCollection<Training> GetAll();
    Training? GetById(Guid id);
}
