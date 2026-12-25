using System.Security.Cryptography;
using System.Text;

namespace Api.Features.Login;

public sealed record LoginRequest(string? Username, string? Password);
public sealed record LoginResponse(string Token);
public sealed record ErrorResponse(string Error);

public static class LoginEndpoint
{
    public static void MapLogin(this IEndpointRouteBuilder routes) =>
        routes.MapPost("/api/v1/login", HandleAsync);

    private static async Task<IResult> HandleAsync(
        LoginRequest request,
        UserRepository users,
        TokenService tokens,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return InvalidCredentials();
        }

        var user = await users.FindByUsernameAsync(request.Username, cancellationToken);

        return user is not null && PasswordMatches(request.Password, user.PasswordHash)
            ? Results.Ok(new LoginResponse(tokens.Create(user)))
            : InvalidCredentials();
    }

    // Same response for every failure, so callers cannot tell which usernames exist
    private static IResult InvalidCredentials() =>
        Results.Json(
            new ErrorResponse("Invalid username or password"),
            statusCode: StatusCodes.Status401Unauthorized);

    private static bool PasswordMatches(string password, string storedHash)
    {
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

        return CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(hash),
            Encoding.ASCII.GetBytes(storedHash.ToLowerInvariant()));
    }
}
