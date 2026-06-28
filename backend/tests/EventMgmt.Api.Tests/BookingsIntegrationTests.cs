using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using EventMgmt.Api.DTOs;

namespace EventMgmt.Api.Tests;

public class BookingsIntegrationTests
{
    [Fact]
    public async Task CreateBooking_WithValidAttendeeToken_ReturnsOk()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var login = await client.PostAsJsonAsync("/auth/login", new LoginRequest("attendee", "Attendee@123"));
        var auth = await login.Content.ReadFromJsonAsync<AuthResponseDto>(TestJson.Default);
        Assert.NotNull(auth);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var response = await client.PostAsJsonAsync("/bookings", new CreateBookingRequest(1, 1));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<BookingResponseDto>(TestJson.Default);
        Assert.NotNull(payload);
        Assert.Equal(1, payload!.Tickets);
    }

    [Fact]
    public async Task CreateBooking_DuplicateEventBooking_ReturnsConflict()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var login = await client.PostAsJsonAsync("/auth/login", new LoginRequest("attendee", "Attendee@123"));
        var auth = await login.Content.ReadFromJsonAsync<AuthResponseDto>(TestJson.Default);
        Assert.NotNull(auth);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var first = await client.PostAsJsonAsync("/bookings", new CreateBookingRequest(1, 1));
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        var second = await client.PostAsJsonAsync("/bookings", new CreateBookingRequest(1, 1));
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task GetMyBookings_AfterCreate_ReturnsAtLeastOneItem()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var login = await client.PostAsJsonAsync("/auth/login", new LoginRequest("attendee", "Attendee@123"));
        var auth = await login.Content.ReadFromJsonAsync<AuthResponseDto>(TestJson.Default);
        Assert.NotNull(auth);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        await client.PostAsJsonAsync("/bookings", new CreateBookingRequest(1, 2));

        var response = await client.GetAsync("/bookings/my");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<List<Dictionary<string, object>>>(TestJson.Default);
        Assert.NotNull(payload);
        Assert.NotEmpty(payload!);
    }
}
