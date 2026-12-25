using System.Text.Json.Serialization;

namespace Api.Features.SearchParcel;

public sealed record SearchParcelRequest(
    int? Page,
    int? PageSize,
    SearchCriteria? QueryParams,
    [property: JsonPropertyName("fields_to_return")] IReadOnlyList<string>? FieldsToReturn,
    SearchSort? Sort);

public sealed record SearchCriteria(
    [property: JsonPropertyName("parcel_no")] string? ParcelNo,
    [property: JsonPropertyName("cadastremap_no")] string? CadastreMapNo);

public sealed record SearchSort(string? Field, string? Direction);

/// <summary>Each item holds only the requested fields. Total counts the matches on all pages.</summary>
public sealed record SearchParcelResponse(
    int Page,
    int PageSize,
    int Total,
    SearchCriteria SearchCriteria,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Items);
