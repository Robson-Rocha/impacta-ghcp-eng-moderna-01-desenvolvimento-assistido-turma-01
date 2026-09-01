using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TrainingCatalog.Application;

namespace TrainingCatalog.Api.Tests;

public sealed class TrainingLifecycleTests
{
    [Fact]
    public async Task AllEndpointsSharePersistedCatalog()
    {
        using var factory = new TrainingCatalogApiFactory();
        using var client = factory.CreateClient();
        var creationRequest = new CreateTrainingRequest(
            "Fundamentos de C#",
            "Introdução ao C#",
            "2026-09-15",
            8);

        var creationResponse = await client.PostAsJsonAsync("/api/trainings", creationRequest);

        Assert.Equal(HttpStatusCode.Created, creationResponse.StatusCode);
        var createdTraining = await creationResponse.Content.ReadFromJsonAsync<Training>();
        Assert.NotNull(createdTraining);
        Assert.NotEqual(Guid.Empty, createdTraining.Id);
        Assert.Equal($"/api/trainings/{createdTraining.Id}", creationResponse.Headers.Location?.OriginalString);
        Assert.Equal(creationRequest.Title, createdTraining.Title);
        Assert.Equal(creationRequest.Description, createdTraining.Description);
        Assert.Equal(DateOnly.Parse(creationRequest.StartDate!), createdTraining.StartDate);
        Assert.Equal(creationRequest.DurationHours, createdTraining.DurationHours);

        var listingResponse = await client.GetAsync("/api/trainings");

        Assert.Equal(HttpStatusCode.OK, listingResponse.StatusCode);
        var listedTrainings = await listingResponse.Content.ReadFromJsonAsync<Training[]>();
        var listedTraining = Assert.Single(listedTrainings!);
        Assert.Equal(createdTraining, listedTraining);

        var updateRequest = new CreateTrainingRequest(
            "C# Avançado",
            "Tópicos avançados de C#",
            "2026-09-16",
            16);

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/trainings/{createdTraining.Id}",
            updateRequest);

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updatedTraining = await updateResponse.Content.ReadFromJsonAsync<Training>();
        Assert.NotNull(updatedTraining);
        Assert.Equal(createdTraining.Id, updatedTraining.Id);
        Assert.Equal(updateRequest.Title, updatedTraining.Title);
        Assert.Equal(updateRequest.Description, updatedTraining.Description);
        Assert.Equal(DateOnly.Parse(updateRequest.StartDate!), updatedTraining.StartDate);
        Assert.Equal(updateRequest.DurationHours, updatedTraining.DurationHours);

        var retrievalResponse = await client.GetAsync($"/api/trainings/{createdTraining.Id}");

        Assert.Equal(HttpStatusCode.OK, retrievalResponse.StatusCode);
        var retrievedTraining = await retrievalResponse.Content.ReadFromJsonAsync<Training>();
        Assert.Equal(updatedTraining, retrievedTraining);

        var deletionResponse = await client.DeleteAsync($"/api/trainings/{createdTraining.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deletionResponse.StatusCode);

        var deletedTrainingResponse = await client.GetAsync($"/api/trainings/{createdTraining.Id}");

        Assert.Equal(HttpStatusCode.NotFound, deletedTrainingResponse.StatusCode);

        var invalidRequest = creationRequest with { Title = "" };
        var validationResponse = await client.PostAsJsonAsync("/api/trainings", invalidRequest);

        Assert.Equal(HttpStatusCode.BadRequest, validationResponse.StatusCode);
        using var validationError = JsonDocument.Parse(await validationResponse.Content.ReadAsStringAsync());
        Assert.Equal(
            "O título é obrigatório.",
            validationError.RootElement.GetProperty("errors").GetProperty("title")[0].GetString());
    }
}