using System.Globalization;
using NetTopologySuite.IO;

namespace Api.Features.SearchParcel;

public sealed record ParcelLocation(string Lat, string Lng);
public sealed record ParcelInfo(string? Area, string? District, string? No);

/// <summary>The names allowed in fields_to_return, and how each one is read from a parcel.</summary>
public static class ParcelFields
{
    private static readonly Dictionary<string, Func<Parcel, object?>> Readers = new()
    {
        ["cadastremapno"] = p => p.CadastreMapNo,
        ["ownername"] = p => p.OwnerCheck,
        ["location"] = p => Centroid(p.Geom),
        ["parcel_info"] = p => new ParcelInfo(p.Area, p.District, p.ParcelNo),
        // Not in the specification: columns shown by requirements/search_parcels.html
        ["road"] = p => p.Road,
        ["purpose"] = p => p.Purpose,
        ["updated"] = p => p.Updated,
    };

    /// <summary>Returned when the request does not list any fields.</summary>
    public static readonly IReadOnlyList<string> Default =
        ["cadastremapno", "ownername", "location", "parcel_info"];

    public static IEnumerable<string> Names => Readers.Keys;

    public static bool IsKnown(string? name) => name is not null && Readers.ContainsKey(name);

    public static IReadOnlyDictionary<string, object?> Select(Parcel parcel, IEnumerable<string> fields) =>
        fields.Distinct().ToDictionary(name => name, name => Readers[name](parcel));

    // geom is WKT in WGS 84 (EPSG:4326), where X is the longitude and Y the latitude
    private static ParcelLocation? Centroid(string? wkt)
    {
        if (string.IsNullOrWhiteSpace(wkt))
        {
            return null;
        }

        var centroid = new WKTReader().Read(wkt).Centroid;
        return centroid.IsEmpty ? null : new ParcelLocation(Format(centroid.Y), Format(centroid.X));
    }

    // 6 decimals is about 10 cm
    private static string Format(double degrees) => degrees.ToString("F6", CultureInfo.InvariantCulture);
}
