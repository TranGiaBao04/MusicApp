using System;
using System.Globalization;
using System.Windows.Data;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter để chuyển đổi IsFavorite boolean thành text hiển thị.
    /// True → "Remove from Favorites"
    /// False → "Add to Favorite"
    /// </summary>
    public class FavoriteToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isFavorite)
            {
                //  Dùng text thuần túy thay vì emoji để tránh lỗi encoding
                return isFavorite
                   ? "Remove from Favorites"
                   : "Add to Favorite";
            }

            return "Add to Favorite";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
