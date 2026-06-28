using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EventMgmt.Api.DTOs;

namespace EventMgmt.Api.Tests;

public class EventsIntegrationTests
{
    [Fact]
    public async Task GetEvents_ReturnsSeededEvents()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/events");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<List<EventResponseDto>>(TestJson.Default);
        Assert.NotNull(payload);
        Assert.True(payload!.Count >= 2);
    }

    [Fact]
    public async Task PostEvent_WithoutToken_ReturnsUnauthorized()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/events", new EventUpsertRequest(
            "Unauthorized Event",
            DateTime.UtcNow.AddDays(5),
            "Pune",
            "Should fail",
            50
        ));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostEvent_WithOrganizerToken_ReturnsCreated()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var login = await client.PostAsJsonAsync("/auth/login", new LoginRequest("organizer", "Organizer@123"));
        var auth = await login.Content.ReadFromJsonAsync<AuthResponseDto>(TestJson.Default);
        Assert.NotNull(auth);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var response = await client.PostAsJsonAsync("/events", new EventUpsertRequest(
            "Testing Conference",
            DateTime.UtcNow.AddDays(21),
            "Chennai",
            "Integration test event",
            120
        ));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
