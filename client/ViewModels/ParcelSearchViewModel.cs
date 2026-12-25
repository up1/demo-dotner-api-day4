using System.Collections.ObjectModel;
using Client.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class ParcelSearchViewModel : ObservableObject
{
    private readonly IParcelSearch _parcels;
    private readonly Action _signOut;
    private readonly SortColumn[] _columns;

    // The query behind the current results. Text typed in the filter boxes is
    // not part of it until the user searches.
    private ParcelQuery _query = new("", "", ParcelSortField.ParcelNo, Descending: false, Page: 1, PageSize: 8);

    [ObservableProperty]
    private string? _parcelNo;

    [ObservableProperty]
    private string? _cadastreMapNo;

    [ObservableProperty]
    private int _pageSize = 8;

    [ObservableProperty]
    private IReadOnlyList<Parcel> _items = [];

    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string? _sortSummary;

    [ObservableProperty]
    private string? _rangeSummary;

    [ObservableProperty]
    private string? _pageSummary;

    public ParcelSearchViewModel(IParcelSearch parcels, Session session, Action signOut)
    {
        _parcels = parcels;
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

        // Show the full registry first
        SearchCommand.Execute(null);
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
    private Task SearchAsync() => LoadAsync(_query with
    {
        ParcelNo = ParcelNo?.Trim() ?? "",
        CadastreMapNo = CadastreMapNo?.Trim() ?? "",
        Page = 1,
    });

    [RelayCommand]
    private Task ClearAsync()
    {
        ParcelNo = null;
        CadastreMapNo = null;
        return SearchAsync();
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
    private void SignOut() => _signOut();

    private bool HasPreviousPage => _query.Page > 1;
    private bool HasNextPage => _query.Page < Pages.Count;

    partial void OnPageSizeChanged(int value) => _ = LoadAsync(_query with { PageSize = value, Page = 1 });

    private async Task LoadAsync(ParcelQuery query)
    {
        var result = await _parcels.SearchAsync(query);

        _query = query;
        Items = result.Items;
        IsEmpty = result.Total == 0;
        UpdateSort();
        UpdatePaging(result);
    }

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
        var pageCount = Math.Max(1, (int)Math.Ceiling(result.Total / (double)_query.PageSize));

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
