namespace Client.Services;

public sealed record Parcel(
    string ParcelNo,
    string CadastreMapNo,
    string District,
    string Address,
    string Zoning,
    int AreaSqm,
    string Owner,
    DateOnly Updated);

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

/// <summary>Empty filters match every parcel. Page starts at 1.</summary>
public sealed record ParcelQuery(
    string ParcelNo,
    string CadastreMapNo,
    ParcelSortField SortBy,
    bool Descending,
    int Page,
    int PageSize);

/// <summary>One page of results. Total counts the matches on all pages.</summary>
public sealed record ParcelPage(IReadOnlyList<Parcel> Items, int Total);

public interface IParcelSearch
{
    Task<ParcelPage> SearchAsync(ParcelQuery query);
}
