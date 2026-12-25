using System.Security.Claims;
using Api.Features.Login;

namespace Api.Features.SearchParcel;

public static class SearchParcelEndpoint
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    public static void MapSearchParcel(this IEndpointRouteBuilder routes) =>
        routes.MapPost("/api/parcels/search", HandleAsync).RequireAuthorization();

    private static async Task<IResult> HandleAsync(
        SearchParcelRequest request,
        ClaimsPrincipal user,
        ParcelRepository parcels,
        CancellationToken cancellationToken)
    {
        var access = ParcelAccess.FromToken(user);
        if (access is null)
        {
            return Error("You do not have access to any parcels", StatusCodes.Status403Forbidden);
        }

        if (Validate(request) is { } error)
        {
            return Error(error, StatusCodes.Status400BadRequest);
        }

        var criteria = new SearchCriteria(
            request.QueryParams!.ParcelNo!.Trim(),
            request.QueryParams.CadastreMapNo!.Trim());
        var search = new ParcelSearch(
            criteria.ParcelNo!,
            criteria.CadastreMapNo!,
            access,
            request.Sort?.Field ?? ParcelRepository.DefaultSortField,
            request.Sort?.Direction == "desc",
            request.Page ?? 1,
            request.PageSize ?? DefaultPageSize);

        var (total, items) = await parcels.SearchAsync(search, cancellationToken);
        var fields = request.FieldsToReturn is { Count: > 0 } requested ? requested : ParcelFields.Default;

        return Results.Ok(new SearchParcelResponse(
            search.Page,
            search.PageSize,
            total,
            criteria,
            items.Select(parcel => ParcelFields.Select(parcel, fields)).ToList()));
    }

    private static string? Validate(SearchParcelRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.QueryParams?.ParcelNo))
        {
            return "parcel_no is required";
        }
        if (string.IsNullOrWhiteSpace(request.QueryParams.CadastreMapNo))
        {
            return "cadastremap_no is required";
        }
        if (request.Page < 1)
        {
            return "page must be 1 or greater";
        }
        if (request.PageSize is < 1 or > MaxPageSize)
        {
            return $"pageSize must be between 1 and {MaxPageSize}";
        }
        if (request.FieldsToReturn?.Any(name => !ParcelFields.IsKnown(name)) == true)
        {
            return $"fields_to_return can only contain: {string.Join(", ", ParcelFields.Names)}";
        }
        if (request.Sort?.Field is { } field && !ParcelRepository.IsSortField(field))
        {
            return $"sort.field must be one of: {string.Join(", ", ParcelRepository.SortFields)}";
        }
        if (request.Sort?.Direction is not (null or "asc" or "desc"))
        {
            return "sort.direction must be asc or desc";
        }

        return null;
    }

    private static IResult Error(string message, int statusCode) =>
        Results.Json(new ErrorResponse(message), statusCode: statusCode);
}
