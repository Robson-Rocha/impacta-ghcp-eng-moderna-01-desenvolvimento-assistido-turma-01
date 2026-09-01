using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TrainingCatalog.Application;
using TrainingCatalog.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var configuredConnectionString = builder.Configuration.GetConnectionString("TrainingCatalog")
	?? throw new InvalidOperationException("A connection string 'TrainingCatalog' não foi configurada.");
var connectionString = new SqliteConnectionStringBuilder(configuredConnectionString);

if (connectionString.DataSource != ":memory:" && !Path.IsPathRooted(connectionString.DataSource))
{
	connectionString.DataSource = Path.Combine(builder.Environment.ContentRootPath, connectionString.DataSource);
}

var databaseDirectory = Path.GetDirectoryName(connectionString.DataSource);

if (!string.IsNullOrEmpty(databaseDirectory))
{
	Directory.CreateDirectory(databaseDirectory);
}

builder.Services.AddDbContext<TrainingCatalogDbContext>(options => options.UseSqlite(connectionString.ToString()));
builder.Services.AddScoped<ITrainingStore, EfTrainingStore>();
var clientOrigins = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
	builder.Configuration["ClientOrigin"] ?? "http://localhost:5152",
	"http://127.0.0.1:5152"
};
var codespaceName = Environment.GetEnvironmentVariable("CODESPACE_NAME");
var forwardingDomain = Environment.GetEnvironmentVariable("GITHUB_CODESPACES_PORT_FORWARDING_DOMAIN");

if (!string.IsNullOrEmpty(codespaceName) && !string.IsNullOrEmpty(forwardingDomain))
{
	clientOrigins.Add($"https://{codespaceName}-5152.{forwardingDomain}");
}

builder.Services.AddCors(options => options.AddPolicy("Client", policy => policy
	.WithOrigins([.. clientOrigins])
	.AllowAnyHeader()
	.AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
	app.UseCors("Client");
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.MapPost("/api/trainings", async (CreateTrainingRequest request, ITrainingStore store, CancellationToken cancellationToken) =>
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

	var startDate = default(DateOnly);

	if (string.IsNullOrWhiteSpace(request.StartDate) ||
		!DateOnly.TryParseExact(request.StartDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
	{
		errors["startDate"] = ["A data de início deve ser informada no formato YYYY-MM-DD."];
	}

	if (request.DurationHours <= 0)
	{
		errors["durationHours"] = ["A carga horária deve ser maior que zero."];
	}

	if (errors.Count > 0)
	{
		return Results.BadRequest(new { errors });
	}

	var training = new Training(
		Guid.NewGuid(),
		request.Title!,
		request.Description!,
		startDate,
		request.DurationHours);

	if (!await store.TryAddAsync(training, cancellationToken))
	{
		return Results.Conflict(new
		{
			errors = new Dictionary<string, string[]>
			{
				["startDate"] = ["Já existe um treinamento com esta data de início."]
			}
		});
	}

	return Results.Created($"/api/trainings/{training.Id}", training);
})
	.Produces<Training>(StatusCodes.Status201Created)
	.Produces(StatusCodes.Status400BadRequest)
	.Produces(StatusCodes.Status409Conflict);

app.MapGet("/api/trainings", async (ITrainingStore store, CancellationToken cancellationToken) =>
	Results.Ok(await store.GetAllAsync(cancellationToken)))
	.Produces<IReadOnlyCollection<Training>>(StatusCodes.Status200OK);

app.MapGet("/api/trainings/{id:guid}", async (Guid id, ITrainingStore store, CancellationToken cancellationToken) =>
{
	var training = await store.GetByIdAsync(id, cancellationToken);
	return training is null ? Results.NotFound() : Results.Ok(training);
})
	.Produces<Training>(StatusCodes.Status200OK)
	.Produces(StatusCodes.Status404NotFound);

app.MapPut("/api/trainings/{id:guid}", async (Guid id, CreateTrainingRequest request, ITrainingStore store, CancellationToken cancellationToken) =>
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

	var startDate = default(DateOnly);

	if (string.IsNullOrWhiteSpace(request.StartDate) ||
		!DateOnly.TryParseExact(request.StartDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
	{
		errors["startDate"] = ["A data de início deve ser informada no formato YYYY-MM-DD."];
	}

	if (request.DurationHours <= 0)
	{
		errors["durationHours"] = ["A carga horária deve ser maior que zero."];
	}

	if (errors.Count > 0)
	{
		return Results.BadRequest(new { errors });
	}

	var training = new Training(
		id,
		request.Title!,
		request.Description!,
		startDate,
		request.DurationHours);

	return await store.UpdateAsync(training, cancellationToken) switch
	{
		UpdateTrainingResult.Updated => Results.Ok(training),
		UpdateTrainingResult.NotFound => Results.NotFound(),
		UpdateTrainingResult.StartDateConflict => Results.Conflict(new
		{
			errors = new Dictionary<string, string[]>
			{
				["startDate"] = ["Já existe um treinamento com esta data de início."]
			}
		}),
		_ => throw new InvalidOperationException("Resultado de atualização desconhecido.")
	};
})
	.Produces<Training>(StatusCodes.Status200OK)
	.Produces(StatusCodes.Status400BadRequest)
	.Produces(StatusCodes.Status404NotFound)
	.Produces(StatusCodes.Status409Conflict);

app.MapDelete("/api/trainings/{id:guid}", async (Guid id, ITrainingStore store, CancellationToken cancellationToken) =>
	await store.DeleteAsync(id, cancellationToken) ? Results.NoContent() : Results.NotFound())
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound);

app.Run();

public partial class Program;
