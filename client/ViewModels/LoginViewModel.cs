using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class LoginViewModel(AuthClient auth, Action<Session> onLoggedIn) : ObservableObject
{
    [ObservableProperty]
    private string? _username;

    [ObservableProperty]
    private string? _password;

    [ObservableProperty]
    private bool _isPasswordVisible;

    [ObservableProperty]
    private string? _errorMessage;

    // The generated command is disabled while running, which prevents double submits
    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = (string.IsNullOrWhiteSpace(Username), string.IsNullOrWhiteSpace(Password)) switch
        {
            (true, true) => "Enter both your username and password to continue.",
            (true, false) => "Enter your employee username.",
            (false, true) => "Enter your password.",
            _ => null,
        };
        if (ErrorMessage is not null)
        {
            return;
        }

        var result = await auth.LoginAsync(Username!.Trim(), Password!);
        Password = null;

        if (result.Token is null)
        {
            ErrorMessage = result.Error;
            return;
        }

        var claims = TokenClaims.TryRead(result.Token);
        if (claims is null)
        {
            ErrorMessage = "The server returned an unexpected response.";
            return;
        }

        onLoggedIn(new Session(result.Token, claims));
    }
}
