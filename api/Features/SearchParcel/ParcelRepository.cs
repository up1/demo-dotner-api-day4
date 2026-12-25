using Npgsql;
using NpgsqlTypes;

namespace Api.Features.SearchParcel;

/// <summary>The columns of the parcel table that the search can return.</summary>
public sealed record Parcel(
    string? ParcelNo,
    string? CadastreMapNo,
    string? Road,
    string? District,
    string? Purpose,
    string? Area,
    string? Geom,
    string? OwnerCheck,
    string? Updated);

public sealed record ParcelSearch(
    string ParcelNo,
    string CadastreMapNo,
    ParcelAccess Access,
    string SortField,
    bool Descending,
    int Page,
    int PageSize);

public sealed class ParcelRepository(NpgsqlDataSource dataSource)
{
    // Only these expressions reach ORDER BY; text from the request never does
    private static readonly Dictionary<string, string> SortExpressions = new()
    {
        ["parcel_no"] = "parcelno",
        ["cadastremap_no"] = "cadastremapno",
        ["district"] = "district",
        ["purpose"] = "purpose",
        // area is text in the table, so sort by its numeric value
        ["area"] = @"CASE WHEN area ~ '^\d+(\.\d+)?$' THEN area::numeric END",
        ["ownername"] = "owner_check",
        ["updated"] = "updated",
    };

    // strpos instead of LIKE, so % and _ in the input are ordinary characters
    private const string Where =
        """
        WHERE strpos(lower(parcelno), lower($1)) > 0
          AND strpos(lower(cadastremapno), lower($2)) > 0
          AND ($3 IS NULL OR province = $3)
          AND ($4 IS NULL OR district = $4)
        """;

    public const string DefaultSortField = "parcel_no";

    public static IEnumerable<string> SortFields => SortExpressions.Keys;

    public static bool IsSortField(string name) => SortExpressions.ContainsKey(name);

    public async Task<(int Total, IReadOnlyList<Parcel> Items)> SearchAsync(
        ParcelSearch search, CancellationToken cancellationToken)
    {
        var direction = search.Descending ? "DESC" : "ASC";

        var count = new NpgsqlBatchCommand($"SELECT count(*)::int FROM parcel {Where}");
        AddFilters(count, search);

        // gid makes the order unique, so paging never repeats or skips a parcel
        var page = new NpgsqlBatchCommand(
            $"""
            SELECT parcelno, cadastremapno, road, district, purpose, area, geom, owner_check, updated
            FROM parcel
            {Where}
            ORDER BY {SortExpressions[search.SortField]} {direction} NULLS LAST, gid
            LIMIT $5 OFFSET $6
            """);
        AddFilters(page, search);
        page.Parameters.AddWithValue(search.PageSize);
        page.Parameters.AddWithValue((search.Page - 1L) * search.PageSize);

        await using var batch = dataSource.CreateBatch();
        batch.BatchCommands.Add(count);
        batch.BatchCommands.Add(page);

        await using var reader = await batch.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        var total = reader.GetInt32(0);

        await reader.NextResultAsync(cancellationToken);
        var items = new List<Parcel>();
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new Parcel(
                Text(0), Text(1), Text(2), Text(3), Text(4), Text(5), Text(6), Text(7), Text(8)));
        }

        return (total, items);

        string? Text(int column) => reader.IsDBNull(column) ? null : reader.GetString(column);
    }

    private static void AddFilters(NpgsqlBatchCommand command, ParcelSearch search)
    {
        foreach (var value in new[]
                 {
                     search.ParcelNo, search.CadastreMapNo, search.Access.ProvinceId, search.Access.DistrictId,
                 })
        {
            // The type is explicit because PostgreSQL cannot infer it from a null
            command.Parameters.Add(new NpgsqlParameter
            {
                Value = (object?)value ?? DBNull.Value,
                NpgsqlDbType = NpgsqlDbType.Text,
            });
        }
    }
}
