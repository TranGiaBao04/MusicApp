using System;
using System.Globalization;
using System.Windows.Data;
using MaterialDesignThemes.Wpf;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter để chuyển đổi IsFavorite boolean thành MaterialDesign icon.
    /// </summary>
    public class FavoriteToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isFavorite)
            {
                
                return isFavorite ? PackIconKind.HeartBroken : PackIconKind.Heart;
            }

            return PackIconKind.Heart;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
