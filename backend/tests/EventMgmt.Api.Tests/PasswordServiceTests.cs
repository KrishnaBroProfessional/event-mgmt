using EventMgmt.Api.Services;
using Microsoft.Extensions.Configuration;

namespace EventMgmt.Api.Tests;

public class PasswordServiceTests
{
    [Fact]
    public void HashPassword_IsDeterministic_WithSameInput()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "tests-secret-key"
            })
            .Build();

        var service = new PasswordService(config);

        var hash1 = service.HashPassword("Password@123");
        var hash2 = service.HashPassword("Password@123");

        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void Verify_ReturnsTrueForCorrectPassword_AndFalseForWrongPassword()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "tests-secret-key"
            })
            .Build();

        var service = new PasswordService(config);
        var hash = service.HashPassword("Password@123");

        Assert.True(service.Verify("Password@123", hash));
        Assert.False(service.Verify("wrong", hash));
    }
}
