using System.Globalization;

namespace YojanaSetu.Mobile.Converters;

public sealed class BookmarkIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool isBookmarked && isBookmarked ? "★" : "☆";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
