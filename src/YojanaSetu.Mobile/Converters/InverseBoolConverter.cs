using System.Globalization;

namespace YojanaSetu.Mobile.Converters;

public sealed class InverseBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool booleanValue && !booleanValue;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool booleanValue && !booleanValue;
}
