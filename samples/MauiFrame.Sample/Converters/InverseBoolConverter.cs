using System.Globalization;

namespace MauiFrame.Sample.Converters;

/// <summary>Inverts a boolean — used for IsVisible bindings.</summary>
public sealed class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is false;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is false;
}
