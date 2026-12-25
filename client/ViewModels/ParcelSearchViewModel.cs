using System.Collections.ObjectModel;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class ParcelSearchViewModel : ObservableObject
{
    private readonly IParcelSearch _parcels;
    private readonly string _token;
    private readonly Action<string?> _signOut;
    private readonly SortColumn[] _columns;

    // The query behind the current results. Text typed in the filter boxes is
    // not part of it until the user searches.
    private ParcelQuery _query = new("", "", ParcelSortField.ParcelNo, Descending: false, Page: 1, PageSize: 8);

    // Identifies the latest request, so a slower, older response cannot replace its results
    private int _loadId;

    [ObservableProperty]
    private string? _parcelNo;

    [ObservableProperty]
    private string? _cadastreMapNo;

    [ObservableProperty]
    private int _pageSize = 8;

    [ObservableProperty]
    private IReadOnlyList<Parcel> _items = [];

    /// <summary>True until the first search, and again after the filters are cleared.</summary>
    [ObservableProperty]
    private bool _isPromptVisible;

    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string? _sortSummary;

    [ObservableProperty]
    private string? _rangeSummary;

    [ObservableProperty]
    private string? _pageSummary;

    public ParcelSearchViewModel(IParcelSearch parcels, Session session, Action<string?> signOut)
    {
        _parcels = parcels;
        _token = session.Token;
        _signOut = signOut;

        Username = session.Claims.Username;
        Access = session.Claims switch
        {
            { ProvinceId: { } id } => $"{session.Claims.Role} (province {id})",
            { DistrictId: { } id } => $"{session.Claims.Role} (district {id})",
            _ => session.Claims.Role,
        };

        ParcelNoColumn = new("Parcel No.", "parcel_no", ParcelSortField.ParcelNo, SortCommand);
        CadastreMapNoColumn = new("Cadastre Map No.", "cadastremap_no", ParcelSortField.CadastreMapNo, SortCommand);
        DistrictColumn = new("District", "district", ParcelSortField.District, SortCommand);
        ZoningColumn = new("Zoning", "zoning", ParcelSortField.Zoning, SortCommand);
        AreaColumn = new("Area (m²)", "area_sqm", ParcelSortField.Area, SortCommand);
        OwnerColumn = new("Registered Owner", "owner", ParcelSortField.Owner, SortCommand);
        UpdatedColumn = new("Updated", "updated", ParcelSortField.Updated, SortCommand);
        _columns =
        [
            ParcelNoColumn, CadastreMapNoColumn, DistrictColumn, ZoningColumn, AreaColumn, OwnerColumn, UpdatedColumn,
        ];

        ShowPage(_query, ParcelPage.Empty);
    }

    public string? Username { get; }
    public string? Access { get; }

    public SortColumn ParcelNoColumn { get; }
    public SortColumn CadastreMapNoColumn { get; }
    public SortColumn DistrictColumn { get; }
    public SortColumn ZoningColumn { get; }
    public SortColumn AreaColumn { get; }
    public SortColumn OwnerColumn { get; }
    public SortColumn UpdatedColumn { get; }

    public int[] PageSizes { get; } = [8, 12, 24];

    public ObservableCollection<PageLink> Pages { get; } = [];

    [RelayCommand]
    private async Task SearchAsync()
    {
        var query = _query with
        {
            ParcelNo = ParcelNo?.Trim() ?? "",
            CadastreMapNo = CadastreMapNo?.Trim() ?? "",
            Page = 1,
        };

        ErrorMessage = (query.ParcelNo, query.CadastreMapNo) switch
        {
            ("", "") => "Enter both a parcel number and a cadastre map number to search.",
            ("", _) => "Enter a parcel number.",
            (_, "") => "Enter a cadastre map number.",
            _ => null,
        };
        if (ErrorMessage is null)
        {
            await LoadAsync(query);
        }
    }

    [RelayCommand]
    private Task ClearAsync()
    {
        ParcelNo = null;
        CadastreMapNo = null;
        return LoadAsync(_query with { ParcelNo = "", CadastreMapNo = "", Page = 1 });
    }

    [RelayCommand]
    private Task SortAsync(SortColumn column) => LoadAsync(_query with
    {
        SortBy = column.Field,
        Descending = _query.SortBy == column.Field && !_query.Descending,
        Page = 1,
    });

    [RelayCommand]
    private Task GoToPageAsync(int page) => LoadAsync(_query with { Page = page });

    [RelayCommand(CanExecute = nameof(HasPreviousPage))]
    private Task PreviousPageAsync() => GoToPageAsync(_query.Page - 1);

    [RelayCommand(CanExecute = nameof(HasNextPage))]
    private Task NextPageAsync() => GoToPageAsync(_query.Page + 1);

    [RelayCommand]
    private void SignOut()
    {
        _loadId++; // ignore a response that arrives after signing out
        _signOut(null);
    }

    private bool HasPreviousPage => _query.Page > 1;
    private bool HasNextPage => _query.Page < Pages.Count;

    partial void OnPageSizeChanged(int value)
    {
        if (value != _query.PageSize)
        {
            _ = LoadAsync(_query with { PageSize = value, Page = 1 });
        }
    }

    private async Task LoadAsync(ParcelQuery query)
    {
        var loadId = ++_loadId;
        ErrorMessage = null;

        // Without filters there is nothing to ask the API for; keep the sort and page size for the next search
        if (!query.HasFilters)
        {
            ShowPage(query, ParcelPage.Empty);
            return;
        }

        var result = await _parcels.SearchAsync(_token, query);
        if (loadId != _loadId)
        {
            return;
        }

        if (result.SessionExpired)
        {
            _signOut(result.Error);
        }
        else if (result.Page is null)
        {
            // The previous results stay visible, so the page size must match them again
            ErrorMessage = result.Error;
            PageSize = _query.PageSize;
        }
        else if (result.Page is { Items.Count: 0, Total: > 0 })
        {
            // Parcels were removed since the last search and this page no longer exists
            await LoadAsync(query with { Page = PageCount(result.Page.Total, query.PageSize) });
        }
        else
        {
            ShowPage(query, result.Page);
        }
    }

    private void ShowPage(ParcelQuery query, ParcelPage page)
    {
        _query = query;
        Items = page.Items;
        IsPromptVisible = !query.HasFilters;
        IsEmpty = query.HasFilters && page.Total == 0;
        UpdateSort();
        UpdatePaging(page);
    }

    private static int PageCount(int total, int pageSize) =>
        Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));

    private void UpdateSort()
    {
        foreach (var column in _columns)
        {
            column.IsActive = column.Field == _query.SortBy;
            column.IsDescending = column.IsActive && _query.Descending;
        }

        var active = _columns.Single(c => c.IsActive);
        SortSummary = $"Ordered by: {active.Key} ({(_query.Descending ? "DESC" : "ASC")})";
    }

    private void UpdatePaging(ParcelPage result)
    {
        var pageCount = PageCount(result.Total, _query.PageSize);

        // Existing buttons are kept, so the one just clicked does not lose keyboard focus
        while (Pages.Count > pageCount)
        {
            Pages.RemoveAt(Pages.Count - 1);
        }
        while (Pages.Count < pageCount)
        {
            Pages.Add(new PageLink(Pages.Count + 1, GoToPageCommand));
        }
        foreach (var page in Pages)
        {
            page.IsCurrent = page.Number == _query.Page;
        }

        var first = (_query.Page - 1) * _query.PageSize + 1;
        RangeSummary = result.Total == 0
            ? "Showing 0 of 0 parcels"
            : $"Showing {first}–{first + result.Items.Count - 1} of {result.Total} parcels";
        PageSummary = $"Page {_query.Page} of {pageCount} · {result.Total} total records";

        PreviousPageCommand.NotifyCanExecuteChanged();
        NextPageCommand.NotifyCanExecuteChanged();
    }
}
