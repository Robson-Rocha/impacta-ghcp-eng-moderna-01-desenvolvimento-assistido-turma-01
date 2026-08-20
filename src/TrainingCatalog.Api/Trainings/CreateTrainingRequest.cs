namespace TrainingCatalog.Api.Trainings;

public record CreateTrainingRequest(
    string Title,
    string Description,
    DateOnly? StartDate,
    int? DurationHours);
