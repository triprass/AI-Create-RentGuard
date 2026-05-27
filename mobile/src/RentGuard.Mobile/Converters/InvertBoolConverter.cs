using System.Globalization;

namespace RentGuard.Mobile.Converters;

/// <summary>
/// Inverts a boolean value. Used for password visibility toggle.
/// </summary>
public sealed class InvertBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b && !b;
}
