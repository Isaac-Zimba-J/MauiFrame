using System.Globalization;

namespace MauiFrame.Sample.Converters;

/// <summary>Converts a bool InStock value to a display string.</summary>
public sealed class BoolToStockConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "In Stock ✓" : "Out of Stock";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
