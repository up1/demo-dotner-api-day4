using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Client.Services;

/// <summary>Calls POST /api/parcels/search (requirements/api_2_search_parcel.md).</summary>
public sealed class ParcelSearchClient(HttpClient http) : IParcelSearch
{
    // Only the fields shown in the table
    private static readonly string[] Fields =
        ["cadastremapno", "ownername", "parcel_info", "road", "purpose", "updated"];

    private sealed record SearchRequest(
        int Page,
        int PageSize,
        Criteria QueryParams,
        [property: JsonPropertyName("fields_to_return")] string[] FieldsToReturn,
        Sort Sort);

    private sealed record Criteria(
        [property: JsonPropertyName("parcel_no")] string ParcelNo,
        [property: JsonPropertyName("cadastremap_no")] string CadastreMapNo);

    private sealed record Sort(string Field, string Direction);

    private sealed record SearchResponse(int Total, Item[]? Items);

    private sealed record Item(
        string? CadastreMapNo,
        string? OwnerName,
        [property: JsonPropertyName("parcel_info")] ParcelInfo? ParcelInfo,
        string? Road,
        string? Purpose,
        string? Updated);

    private sealed record ParcelInfo(string? Area, string? District, string? No);

    private sealed record ErrorResponse(string? Error);

    public async Task<ParcelSearchResult> SearchAsync(string token, ParcelQuery query)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/parcels/search")
            {
                Headers = { Authorization = new AuthenticationHeaderValue("Bearer", token) },
                Content = JsonContent.Create(new SearchRequest(
                    query.Page,
                    query.PageSize,
                    new Criteria(query.ParcelNo, query.CadastreMapNo),
                    Fields,
                    new Sort(SortName(query.SortBy), query.Descending ? "desc" : "asc"))),
            };
            using var response = await http.SendAsync(request);

            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    var body = await response.Content.ReadFromJsonAsync<SearchResponse>();
                    return body?.Items is null
                        ? Failure("The server returned an unexpected response.")
                        : new ParcelSearchResult(new ParcelPage([.. body.Items.Select(ToParcel)], body.Total), null);

                case HttpStatusCode.Unauthorized:
                    return new ParcelSearchResult(
                        null, "Your session has expired. Please sign in again.", SessionExpired: true);

                case HttpStatusCode.BadRequest or HttpStatusCode.Forbidden:
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    return Failure(error?.Error ?? "The server rejected the search.");

                default:
                    return Failure(
                        $"The server returned an error ({(int)response.StatusCode}). Please try again.");
            }
        }
        catch (HttpRequestException)
        {
            return Failure($"Cannot connect to the server at {http.BaseAddress}");
        }
        catch (TaskCanceledException)
        {
            return Failure("The server took too long to respond. Please try again.");
        }
        catch (JsonException)
        {
            return Failure("The server returned an unexpected response.");
        }
    }

    private static Parcel ToParcel(Item item) => new(
        item.ParcelInfo?.No,
        item.CadastreMapNo,
        item.ParcelInfo?.District,
        item.Road,
        item.Purpose,
        decimal.TryParse(item.ParcelInfo?.Area, NumberStyles.Number, CultureInfo.InvariantCulture, out var area)
            ? area
            : null,
        item.OwnerName,
        item.Updated);

    private static string SortName(ParcelSortField field) => field switch
    {
        ParcelSortField.ParcelNo => "parcel_no",
        ParcelSortField.CadastreMapNo => "cadastremap_no",
        ParcelSortField.District => "district",
        ParcelSortField.Zoning => "purpose",
        ParcelSortField.Area => "area",
        ParcelSortField.Owner => "ownername",
        ParcelSortField.Updated => "updated",
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, "Unknown sort field."),
    };

    private static ParcelSearchResult Failure(string message) => new(null, message);
}
