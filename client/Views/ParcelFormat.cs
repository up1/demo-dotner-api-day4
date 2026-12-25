using System.Globalization;
using Avalonia.Data.Converters;

namespace Client.Views;

/// <summary>
/// Fixed formats for the parcel table. The system culture is not used because it can
/// change the calendar: a Thai locale would show 2569 instead of 2026.
/// </summary>
public static class ParcelFormat
{
    public static readonly IValueConverter Area =
        new FuncValueConverter<int, string>(v => v.ToString("N0", CultureInfo.InvariantCulture));

    public static readonly IValueConverter Date =
        new FuncValueConverter<DateOnly, string>(v => v.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
}
