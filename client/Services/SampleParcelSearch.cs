namespace Client.Services;

/// <summary>
/// Searches the sample records from requirements/search_parcels.html.
/// Replace with an HTTP client once the search API is specified and built.
/// </summary>
public sealed class SampleParcelSearch : IParcelSearch
{
    private static readonly Parcel[] Parcels =
    [
        new("P-104-2210", "CM-08A", "Harbor Ward 1", "14 Wharfside Ave", "C-2", 2180, "Bayside Cold Storage LLC", new DateOnly(2026, 11, 18)),
        new("P-108-4401", "CM-08A", "Harbor Ward 1", "82 Piermont Rd", "IND-1", 4650, "Northport Marine Supply", new DateOnly(2026, 10, 4)),
        new("P-112-0934", "CM-09C", "Old Mill Ward 2", "219 Millbrook St", "R-2", 640, "Elena Rostova", new DateOnly(2026, 12, 2)),
        new("P-119-7720", "CM-09C", "Old Mill Ward 2", "305 Foundry Ln", "MX-2", 1190, "Millwork Commons Trust", new DateOnly(2026, 9, 21)),
        new("P-145-3188", "CM-11A", "Cedar Hills Ward 3", "48 Birchwood Dr", "R-1", 920, "David & Hannah Sato", new DateOnly(2026, 11, 29)),
        new("P-152-6045", "CM-11A", "Cedar Hills Ward 3", "112 Ridgecrest Way", "R-1", 1050, "Arthur Pendelton", new DateOnly(2026, 8, 14)),
        new("P-188-1102", "CM-12D", "Eastgate Ward 5", "704 Turnpike Blvd", "C-2", 3340, "Eastgate Retail Partners", new DateOnly(2026, 12, 11)),
        new("P-204-8812", "CM-14B", "North Basin Ward 4", "19 Canal Lock Rd", "R-1", 1420, "Clara Lindqvist", new DateOnly(2026, 12, 15)),
        new("P-204-8815", "CM-14B", "North Basin Ward 4", "23 Canal Lock Rd", "R-1", 1385, "Tomasz Zielinski", new DateOnly(2026, 10, 30)),
        new("P-209-5501", "CM-14B", "North Basin Ward 4", "88 Alder Creek Ct", "R-2", 780, "Nadia Al-Mansoor", new DateOnly(2026, 11, 5)),
        new("P-214-3390", "CM-15A", "North Basin Ward 4", "410 Basin Pkwy", "MX-2", 2890, "Basin Civic Holdings", new DateOnly(2026, 7, 19)),
        new("P-227-9041", "CM-15A", "South Meadow Ward 6", "17 Orchard Path", "AG-1", 12400, "Greenvale Growers Co-op", new DateOnly(2026, 9, 8)),
        new("P-233-1284", "CM-16E", "South Meadow Ward 6", "95 Pasture Ln", "AG-1", 8750, "Samuel Whitaker", new DateOnly(2026, 6, 25)),
        new("P-241-6620", "CM-16E", "South Meadow Ward 6", "204 Cloverdale Rd", "R-1", 1560, "Priya Subramanian", new DateOnly(2026, 11, 12)),
        new("P-259-0477", "CM-18B", "Civic Center Ward 2", "12 Courthouse Sq", "C-2", 1840, "Municipal Archive Annex", new DateOnly(2026, 12, 1)),
        new("P-264-7810", "CM-18B", "Civic Center Ward 2", "54 Franklin Ave", "C-2", 1120, "Vanguard Title & Escrow", new DateOnly(2026, 10, 17)),
        new("P-278-3902", "CM-19A", "Westfield Ward 7", "615 Depot St", "IND-1", 5420, "Westfield Rail Logistics", new DateOnly(2026, 8, 29)),
        new("P-281-5129", "CM-19A", "Westfield Ward 7", "630 Depot St", "IND-1", 3910, "Apex Concrete & Stone", new DateOnly(2026, 9, 14)),
        new("P-295-8403", "CM-21C", "Westfield Ward 7", "108 Sycamore Ter", "R-2", 695, "Marcus & Sofia Reyes", new DateOnly(2026, 12, 8)),
        new("P-302-1944", "CM-21C", "Cedar Hills Ward 3", "330 Highpoint Blvd", "R-1", 1680, "Kenneth Okafor", new DateOnly(2026, 11, 22)),
        new("P-318-7005", "CM-22A", "Eastgate Ward 5", "912 Commerce Way", "MX-2", 2450, "Eastgate Medical Plaza", new DateOnly(2026, 10, 9)),
        new("P-324-4511", "CM-22A", "Eastgate Ward 5", "940 Commerce Way", "C-2", 1980, "Metro Credit Union", new DateOnly(2026, 12, 19)),
        new("P-339-8820", "CM-24D", "Harbor Ward 1", "5 Lighthouse Pt", "R-1", 1310, "Harborview Preservation", new DateOnly(2026, 7, 31)),
        new("P-346-2109", "CM-24D", "North Basin Ward 4", "77 Lockkeeper Way", "R-2", 830, "Claire Beaumont", new DateOnly(2026, 12, 20)),
    ];

    public Task<ParcelPage> SearchAsync(ParcelQuery query)
    {
        var matches = Parcels
            .Where(p => Contains(p.ParcelNo, query.ParcelNo) && Contains(p.CadastreMapNo, query.CadastreMapNo))
            .ToList();

        var items = Sort(matches, query)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        return Task.FromResult(new ParcelPage(items, matches.Count));
    }

    private static bool Contains(string value, string filter) =>
        value.Contains(filter, StringComparison.OrdinalIgnoreCase);

    private static IEnumerable<Parcel> Sort(IEnumerable<Parcel> parcels, ParcelQuery query)
    {
        return query.SortBy switch
        {
            ParcelSortField.ParcelNo => OrderBy(p => p.ParcelNo, StringComparer.OrdinalIgnoreCase),
            ParcelSortField.CadastreMapNo => OrderBy(p => p.CadastreMapNo, StringComparer.OrdinalIgnoreCase),
            ParcelSortField.District => OrderBy(p => p.District, StringComparer.OrdinalIgnoreCase),
            ParcelSortField.Zoning => OrderBy(p => p.Zoning, StringComparer.OrdinalIgnoreCase),
            ParcelSortField.Area => OrderBy(p => p.AreaSqm),
            ParcelSortField.Owner => OrderBy(p => p.Owner, StringComparer.OrdinalIgnoreCase),
            ParcelSortField.Updated => OrderBy(p => p.Updated),
            _ => throw new ArgumentOutOfRangeException(nameof(query), query.SortBy, "Unknown sort field."),
        };

        // Rows with equal values keep a fixed order, so paging never repeats or skips one
        IEnumerable<Parcel> OrderBy<T>(Func<Parcel, T> key, IComparer<T>? comparer = null) =>
            (query.Descending ? parcels.OrderByDescending(key, comparer) : parcels.OrderBy(key, comparer))
            .ThenBy(p => p.ParcelNo, StringComparer.Ordinal);
    }
}
