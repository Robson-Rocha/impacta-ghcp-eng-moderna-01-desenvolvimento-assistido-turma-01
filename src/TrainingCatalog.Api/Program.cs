using TrainingCatalog.Api.Trainings;
using TrainingCatalog.Domain;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ITrainingStore, InMemoryTrainingStore>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("WebClient", policy =>
    {
        policy.WithOrigins("http://localhost:5175")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("WebClient");

app.MapGet("/api/trainings", (ITrainingStore store) =>
{
    var response = store.GetAll()
        .Select(training => new TrainingResponse(
            training.Id,
            training.Title,
            training.Description,
            training.StartDate,
            training.DurationHours));

    return Results.Ok(response);
});

app.MapGet("/api/trainings/{id:guid}", (Guid id, ITrainingStore store) =>
{
    var training = store.GetById(id);
    if (training is null)
    {
        return Results.NotFound();
    }

    var response = new TrainingResponse(
        training.Id,
        training.Title,
        training.Description,
        training.StartDate,
        training.DurationHours);

    return Results.Ok(response);
});

app.MapPost("/api/trainings", (CreateTrainingRequest request, ITrainingStore store) =>
{
    var errors = new Dictionary<string, string[]>();

    if (string.IsNullOrWhiteSpace(request.Title))
    {
        errors["title"] = ["O título é obrigatório."];
    }

    if (string.IsNullOrWhiteSpace(request.Description))
    {
        errors["description"] = ["A descrição é obrigatória."];
    }

    if (request.StartDate is null)
    {
        errors["startDate"] = ["A data de início é obrigatória."];
    }

    if (request.DurationHours is null || request.DurationHours <= 0)
    {
        errors["durationHours"] = ["A carga horária deve ser maior que zero."];
    }

    if (errors.Count > 0)
    {
        return Results.BadRequest(new { errors });
    }

    var startDate = request.StartDate!.Value;
    var durationHours = request.DurationHours!.Value;

    if (startDate < DateOnly.FromDateTime(DateTime.Today))
    {
        return Results.Conflict(new
        {
            errors = new Dictionary<string, string[]>
            {
                ["startDate"] = ["A data de início deve ser hoje ou futura."]
            }
        });
    }

    if (store.ExistsByStartDate(startDate))
    {
        return Results.Conflict(new
        {
            errors = new Dictionary<string, string[]>
            {
                ["startDate"] = ["Já existe um treinamento com esta data de início."]
            }
        });
    }

    var training = new Training
    {
        Id = Guid.NewGuid(),
        Title = request.Title.Trim(),
        Description = request.Description.Trim(),
        StartDate = startDate,
        DurationHours = durationHours
    };

    store.Add(training);

    var response = new TrainingResponse(
        training.Id,
        training.Title,
        training.Description,
        training.StartDate,
        training.DurationHours);

    return Results.Created($"/api/trainings/{training.Id}", response);
});

app.Run();

public partial class Program;
