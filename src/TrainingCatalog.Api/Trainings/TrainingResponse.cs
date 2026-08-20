namespace TrainingCatalog.Api.Trainings;

public record TrainingResponse(
    Guid Id,
    string Title,
    string Description,
    DateOnly StartDate,
    int DurationHours);
