using System.Net;
using System.Net.Http.Json;
using TrainingCatalog.Api.Trainings;

namespace TrainingCatalog.Tests;

public class ApiStartupTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task PostTrainings_WithValidPayload_ReturnsCreatedWithResource()
    {
        using var client = factory.CreateClient();
        var request = new CreateTrainingRequest(
            "Fundamentos de C#",
            "Introdução à linguagem C#",
            new DateOnly(2026, 9, 15),
            8);

        var response = await client.PostAsJsonAsync("/api/trainings", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var payload = await response.Content.ReadFromJsonAsync<TrainingResponse>();
        Assert.NotNull(payload);
        Assert.NotEqual(Guid.Empty, payload.Id);
        Assert.Equal("Fundamentos de C#", payload.Title);
        Assert.Equal("Introdução à linguagem C#", payload.Description);
        Assert.Equal(new DateOnly(2026, 9, 15), payload.StartDate);
        Assert.Equal(8, payload.DurationHours);
    }

    [Fact]
    public async Task PostTrainings_WithInvalidPayload_ReturnsBadRequestWithErrors()
    {
        using var client = factory.CreateClient();
        var request = new CreateTrainingRequest(
            string.Empty,
            "Introdução ao C#",
            new DateOnly(2026, 9, 15),
            8);

        var response = await client.PostAsJsonAsync("/api/trainings", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<ValidationResponse>();
        Assert.NotNull(payload);
        Assert.True(payload.Errors.ContainsKey("title"));
        Assert.Contains("O título é obrigatório.", payload.Errors["title"]);
    }

    [Fact]
    public async Task PostTrainings_WithPastStartDate_ReturnsConflictWithStartDateError()
    {
        using var client = factory.CreateClient();
        var pastDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
        var request = new CreateTrainingRequest(
            "Treinamento legado",
            "Conteúdo com data inválida",
            pastDate,
            4);

        var response = await client.PostAsJsonAsync("/api/trainings", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<ValidationResponse>();
        Assert.NotNull(payload);
        Assert.True(payload.Errors.ContainsKey("startDate"));
        Assert.Contains("A data de início deve ser hoje ou futura.", payload.Errors["startDate"]);
    }

    [Fact]
    public async Task GetTrainings_WithEmptyCatalog_ReturnsOkWithEmptyCollection()
    {
        await using var emptyCatalogFactory = new CustomWebApplicationFactory();
        using var client = emptyCatalogFactory.CreateClient();

        var response = await client.GetAsync("/api/trainings");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<TrainingResponse[]>();
        Assert.NotNull(payload);
        Assert.Empty(payload);
    }

    [Fact]
    public async Task GetTrainings_AfterCreatingTraining_ReturnsOkWithCreatedTraining()
    {
        await using var catalogFactory = new CustomWebApplicationFactory();
        using var client = catalogFactory.CreateClient();
        var request = new CreateTrainingRequest(
            "APIs com ASP.NET Core",
            "Criação de APIs internas",
            DateOnly.FromDateTime(DateTime.Today.AddDays(10)),
            8);

        var creationResponse = await client.PostAsJsonAsync("/api/trainings", request);
        var response = await client.GetAsync("/api/trainings");

        Assert.Equal(HttpStatusCode.Created, creationResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<TrainingResponse[]>();
        Assert.NotNull(payload);
        var training = Assert.Single(payload);
        Assert.NotEqual(Guid.Empty, training.Id);
        Assert.Equal(request.Title, training.Title);
        Assert.Equal(request.Description, training.Description);
        Assert.Equal(request.StartDate, training.StartDate);
        Assert.Equal(request.DurationHours, training.DurationHours);
    }

    [Fact]
    public async Task GetTrainingById_WithExistingId_ReturnsOkWithTraining()
    {
        await using var catalogFactory = new CustomWebApplicationFactory();
        using var client = catalogFactory.CreateClient();
        var request = new CreateTrainingRequest(
            "Testes automatizados",
            "Práticas de testes com xUnit",
            DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
            6);

        var creationResponse = await client.PostAsJsonAsync("/api/trainings", request);
        var created = await creationResponse.Content.ReadFromJsonAsync<TrainingResponse>();

        var response = await client.GetAsync($"/api/trainings/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<TrainingResponse>();
        Assert.NotNull(payload);
        Assert.Equal(created.Id, payload.Id);
        Assert.Equal(request.Title, payload.Title);
        Assert.Equal(request.Description, payload.Description);
        Assert.Equal(request.StartDate, payload.StartDate);
        Assert.Equal(request.DurationHours, payload.DurationHours);
    }

    [Fact]
    public async Task GetTrainingById_WithNonExistingId_ReturnsNotFound()
    {
        await using var catalogFactory = new CustomWebApplicationFactory();
        using var client = catalogFactory.CreateClient();

        var response = await client.GetAsync($"/api/trainings/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private sealed record ValidationResponse(Dictionary<string, string[]> Errors);
}