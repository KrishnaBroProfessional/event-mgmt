using System.Net;
using System.Net.Http.Json;
using EventMgmt.Api.DTOs;

namespace EventMgmt.Api.Tests;

public class AuthIntegrationTests
{
    [Fact]
    public async Task Login_WithValidSeededUser_ReturnsToken()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest("attendee", "Attendee@123"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<AuthResponseDto>(TestJson.Default);
        Assert.NotNull(payload);
        Assert.False(string.IsNullOrWhiteSpace(payload!.Token));
        Assert.Equal("attendee", payload.Username);
        Assert.Equal("Attendee", payload.Role);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest("attendee", "wrong-pass"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_ThenLogin_WorksForNewUser()
    {
        using var factory = new ApiWebAppFactory();
        using var client = factory.CreateClient();

        var registerResponse = await client.PostAsJsonAsync(
            "/auth/register",
            new RegisterRequest("newuser", "Password@123", "Attendee")
        );

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var loginResponse = await client.PostAsJsonAsync("/auth/login", new LoginRequest("newuser", "Password@123"));

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
    }
}
