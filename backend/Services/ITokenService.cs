using EventMgmt.Api.Models;

namespace EventMgmt.Api.Services;

public interface ITokenService
{
    string CreateToken(User user);
}
