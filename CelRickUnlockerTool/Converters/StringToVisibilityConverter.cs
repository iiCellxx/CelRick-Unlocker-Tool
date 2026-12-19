using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CelRickUnlockerTool.Converters
{
    /// <summary>
    /// Converter: returns Visibility.Visible when the bound string equals the ConverterParameter,
    /// otherwise Visibility.Collapsed.
    /// </summary>
    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.OrdinalIgnoreCase)
                ? Visibility.Visible : Visibility.Collapsed;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}
