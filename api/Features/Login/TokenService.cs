using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Api.Features.Login;

public sealed class TokenService(IOptions<JwtOptions> options)
{
    private readonly JwtOptions _options = options.Value;
    private readonly JsonWebTokenHandler _handler = new();

    public string Create(User user)
    {
        var claims = new Dictionary<string, object>
        {
            [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
            ["username"] = user.Username,
        };

        switch (user.Level)
        {
            case AdministrationLevel.All:
                claims["role"] = "admin";
                break;
            case AdministrationLevel.Province:
                claims["role"] = "user";
                claims["province_id"] = RequireArea(user);
                break;
            case AdministrationLevel.District:
                claims["role"] = "user";
                claims["district_id"] = RequireArea(user);
                break;
            default:
                throw new InvalidOperationException($"User {user.Id} has unknown level {user.Level}.");
        }

        var now = DateTime.UtcNow;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));

        return _handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Claims = claims,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.AddMinutes(_options.ExpiresMinutes),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
        });
    }

    private static int RequireArea(User user) =>
        user.AreaOfResponsibility
        ?? throw new InvalidOperationException($"User {user.Id} has no area_of_responsibility.");
}
