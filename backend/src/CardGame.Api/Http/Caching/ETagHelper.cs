using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace CardGame.Api.Http.Caching;

public static class ETagHelper
{
    public static string Generate<T>(
        Guid gameId,
        DateTimeOffset createdAtUtc,
        T response)
    {
        var json = JsonSerializer.Serialize(response);

        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(json));
        var hash = Convert.ToHexString(hashBytes);

        // Quotes are required by the HTTP spec for entity tags
        return $"\"game:{gameId}:{createdAtUtc.Ticks}:{hash}\"";
    }
}
