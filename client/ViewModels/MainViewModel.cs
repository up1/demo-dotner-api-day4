using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels;

/// <summary>Shows the login page, then the parcel search until the user signs out.</summary>
public partial class MainViewModel : ObservableObject
{
    private readonly AuthClient _auth;
    private readonly IParcelSearch _parcels;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Title))]
    private ObservableObject _currentPage;

    public MainViewModel(AuthClient auth, IParcelSearch parcels)
    {
        _auth = auth;
        _parcels = parcels;
        _currentPage = CreateLogin();
    }

    public string Title => CurrentPage is LoginViewModel
        ? "Employee Login — CadastrePortal"
        : "Parcel Search — CadastrePortal";

    private LoginViewModel CreateLogin(string? message = null) =>
        new(_auth, ShowParcelSearch) { ErrorMessage = message };

    private void ShowParcelSearch(Session session) =>
        CurrentPage = new ParcelSearchViewModel(_parcels, session, signOut: message => CurrentPage = CreateLogin(message));
}
