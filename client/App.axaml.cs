using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Client.Services;
using Client.ViewModels;
using Client.Views;

namespace Client;

public partial class App : Application
{
    private const string DefaultApiUrl = "http://localhost:5080";

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var apiUrl = Environment.GetEnvironmentVariable("API_BASE_URL") ?? DefaultApiUrl;
            var http = new HttpClient
            {
                BaseAddress = new Uri(apiUrl),
                Timeout = TimeSpan.FromSeconds(10),
            };

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(new AuthClient(http), new ParcelSearchClient(http)),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
