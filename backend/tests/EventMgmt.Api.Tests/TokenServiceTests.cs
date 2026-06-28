using System.IdentityModel.Tokens.Jwt;
using EventMgmt.Api.Models;
using EventMgmt.Api.Services;
using Microsoft.Extensions.Configuration;

namespace EventMgmt.Api.Tests;

public class TokenServiceTests
{
    [Fact]
    public void CreateToken_ContainsUserClaims()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "tests-super-secret-key-which-is-long-enough",
                ["Jwt:Issuer"] = "EventMgmt.Api",
                ["Jwt:Audience"] = "EventMgmt.Client"
            })
            .Build();

        var service = new TokenService(config);
        var user = new User
        {
            UserId = 42,
            Username = "alice",
            Role = "Organizer"
        };

        var token = service.CreateToken(user);

        Assert.False(string.IsNullOrWhiteSpace(token));

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Contains(jwt.Claims, c => c.Type.EndsWith("nameidentifier") && c.Value == "42");
        Assert.Contains(jwt.Claims, c => c.Type.EndsWith("name") && c.Value == "alice");
        Assert.Contains(jwt.Claims, c => c.Type.EndsWith("role") && c.Value == "Organizer");
    }
}
