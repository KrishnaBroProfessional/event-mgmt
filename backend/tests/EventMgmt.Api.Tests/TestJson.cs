using System.Text.Json;

namespace EventMgmt.Api.Tests;

public static class TestJson
{
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNameCaseInsensitive = true
    };
}
