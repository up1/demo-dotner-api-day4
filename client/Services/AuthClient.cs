using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Client.Services;

/// <summary>Token is set on success; otherwise Error holds a message for the user.</summary>
public sealed record LoginResult(string? Token, string? Error);

public sealed class AuthClient(HttpClient http)
{
    private sealed record LoginRequest(string Username, string Password);
    private sealed record LoginResponse(string? Token);
    private sealed record ErrorResponse(string? Error);

    public async Task<LoginResult> LoginAsync(string username, string password)
    {
        try
        {
            using var response = await http.PostAsJsonAsync(
                "/api/v1/login", new LoginRequest(username, password));

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return Failure(body?.Error ?? "Invalid username or password");
            }

            if (!response.IsSuccessStatusCode)
            {
                return Failure($"The server returned an error ({(int)response.StatusCode}). Please try again.");
            }

            var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
            return string.IsNullOrEmpty(login?.Token)
                ? Failure("The server returned an unexpected response.")
                : new LoginResult(login.Token, null);
        }
        catch (HttpRequestException)
        {
            return Failure($"Cannot connect to the server at {http.BaseAddress}");
        }
        catch (TaskCanceledException)
        {
            return Failure("The server took too long to respond. Please try again.");
        }
        catch (JsonException)
        {
            return Failure("The server returned an unexpected response.");
        }
    }

    private static LoginResult Failure(string message) => new(null, message);
}
