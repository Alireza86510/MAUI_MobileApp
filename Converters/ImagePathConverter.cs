using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace MauiApp.Converters
{
    public class ImagePathConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not string s) return null;
            if (string.IsNullOrEmpty(s)) return null;

            if (s.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                return ImageSource.FromUri(new Uri(s));

            // Otherwise assume it's an embedded/local image filename
            return ImageSource.FromFile(s);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
