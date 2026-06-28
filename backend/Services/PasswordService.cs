using System.Security.Cryptography;
using System.Text;

namespace EventMgmt.Api.Services;

public class PasswordService(IConfiguration configuration)
{
    public string HashPassword(string password)
    {
        var salt = configuration["Jwt:Key"] ?? "event-mgmt-default-salt";
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password + salt);
        return Convert.ToHexString(sha.ComputeHash(bytes));
    }

    public bool Verify(string password, string hash)
    {
        return HashPassword(password).Equals(hash, StringComparison.OrdinalIgnoreCase);
    }
}
