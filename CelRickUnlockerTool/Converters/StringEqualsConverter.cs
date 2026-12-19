using System;
using System.Globalization;
using System.Windows.Data;

namespace CelRickUnlockerTool.Converters
{
    /// <summary>
    /// One-way converter: true when the bound string equals the ConverterParameter.
    /// Used to keep the brand tiles, function bars and top tabs in sync with navigation.
    /// </summary>
    public class StringEqualsConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.Ordinal);

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
