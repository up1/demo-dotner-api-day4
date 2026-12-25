using System.Buffers.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Client.Services;

/// <summary>
/// Claims read from the JWT for display only. The signature is not checked here:
/// the API is responsible for verifying tokens.
/// </summary>
public sealed record TokenClaims(
    [property: JsonPropertyName("username")] string? Username,
    [property: JsonPropertyName("role")] string? Role,
    [property: JsonPropertyName("province_id")] int? ProvinceId,
    [property: JsonPropertyName("district_id")] int? DistrictId)
{
    public static TokenClaims? TryRead(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<TokenClaims>(Base64Url.DecodeFromChars(parts[1]));
        }
        catch (Exception e) when (e is FormatException or JsonException)
        {
            return null;
        }
    }
}
