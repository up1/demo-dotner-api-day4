namespace Client.Services;

/// <summary>A table row. Values are null when the registry has no data for them.</summary>
public sealed record Parcel(
    string? ParcelNo,
    string? CadastreMapNo,
    string? District,
    string? Address,
    string? Zoning,
    decimal? AreaSqm,
    string? Owner,
    string? Updated);

public enum ParcelSortField
{
    ParcelNo,
    CadastreMapNo,
    District,
    Zoning,
    Area,
    Owner,
    Updated,
}

/// <summary>The API requires both filters. Page starts at 1.</summary>
public sealed record ParcelQuery(
    string ParcelNo,
    string CadastreMapNo,
    ParcelSortField SortBy,
    bool Descending,
    int Page,
    int PageSize)
{
    public bool HasFilters => ParcelNo.Length > 0 && CadastreMapNo.Length > 0;
}

/// <summary>One page of results. Total counts the matches on all pages.</summary>
public sealed record ParcelPage(IReadOnlyList<Parcel> Items, int Total)
{
    public static readonly ParcelPage Empty = new([], 0);
}

/// <summary>Page is set on success; otherwise Error holds a message for the user.</summary>
public sealed record ParcelSearchResult(ParcelPage? Page, string? Error, bool SessionExpired = false);

public interface IParcelSearch
{
    Task<ParcelSearchResult> SearchAsync(string token, ParcelQuery query);
}
