using System.Globalization;
using Avalonia.Data.Converters;

namespace Client.Views;

/// <summary>Fixed formats for the parcel table, independent of the system culture.</summary>
public static class ParcelFormat
{
    public static readonly IValueConverter Area =
        new FuncValueConverter<decimal?, string?>(v => v?.ToString("#,0.##", CultureInfo.InvariantCulture));
}
