using System.Globalization;

namespace MauiFrame.Sample.Converters;

/// <summary>
/// Converts a bool to one of two colours supplied as a pipe-separated parameter.
/// Usage: Converter={StaticResource BoolToColorConverter}, ConverterParameter='#trueHex|#falseHex'
/// </summary>
public sealed class BoolToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var parts = (parameter as string)?.Split('|');
        if (parts?.Length != 2) return Colors.Transparent;
        var hex = value is true ? parts[0] : parts[1];
        return Color.FromArgb(hex);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
