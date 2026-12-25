using System.ComponentModel.DataAnnotations;

namespace Api.Features.Login;

public sealed class JwtOptions
{
    public const string Section = "Jwt";

    // HMAC-SHA256 needs a key of at least 256 bits
    [Required, MinLength(32)]
    public string Key { get; init; } = "";

    [Required]
    public string Issuer { get; init; } = "";

    [Required]
    public string Audience { get; init; } = "";

    [Range(1, 1440)]
    public int ExpiresMinutes { get; init; }
}
