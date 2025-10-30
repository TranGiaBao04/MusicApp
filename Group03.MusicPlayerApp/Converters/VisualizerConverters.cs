using System;
using System.Globalization;
using System.Windows.Data;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter chia ?ôi giá tr? (dùng ?? tính center line trong visualizer).
    /// Owner: TV5 (Special Features Engineer)
    /// 
    /// Usage: Value="300" ? Result="150"
    /// </summary>
    public class HalfValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double doubleValue)
                return doubleValue / 2.0;
            
            if (value is int intValue)
                return intValue / 2.0;
            
            return 0.0;
        }
        
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("HalfValueConverter is one-way only.");
        }
    }
    
    /// <summary>
    /// Converter ??o ng??c BooleanToVisibilityConverter (True ? Hidden, False ? Visible).
    /// Owner: TV5 (Special Features Engineer)
    /// </summary>
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var boolValue = value as bool? ?? false;
            
            // If parameter is "Invert", flip the logic
            if (parameter?.ToString() == "Invert")
                boolValue = !boolValue;
            
            return boolValue ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
        }
        
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}