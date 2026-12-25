using System.Security.Claims;

namespace Api.Features.SearchParcel;

/// <summary>The area a user may search. Null means no limit.</summary>
public sealed record ParcelAccess(string? ProvinceId, string? DistrictId)
{
    /// <summary>Returns null when the token does not grant access to any parcel.</summary>
    public static ParcelAccess? FromToken(ClaimsPrincipal user)
    {
        var provinceId = user.FindFirstValue("province_id");
        var districtId = user.FindFirstValue("district_id");

        return user.FindFirstValue("role") switch
        {
            "admin" => new ParcelAccess(null, null),
            // Without an area, a user must not fall through to "no limit"
            "user" when !string.IsNullOrEmpty(provinceId) || !string.IsNullOrEmpty(districtId) =>
                new ParcelAccess(provinceId, districtId),
            _ => null,
        };
    }
}
