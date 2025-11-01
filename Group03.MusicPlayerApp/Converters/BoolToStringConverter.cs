using System;
using System.Globalization;
using System.Windows.Data;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter ?? chuy?n bool thành string (Playing/Paused)
    /// </summary>
    public class BoolToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isPlaying)
            {
                return isPlaying ? "Playing" : "Paused";
            }
            return "Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
