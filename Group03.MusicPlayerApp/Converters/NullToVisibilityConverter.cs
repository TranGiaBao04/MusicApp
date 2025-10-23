using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter ?? chuyển giá trị null thành Visibility.
    /// - null ? Collapsed
    /// - not null ? Visible
    /// 
    /// 
    /// VÍ DỤ SỬ DỤNG trong XAML:
    /// <Window.Resources>
    ///     <converters:NullToVisibilityConverter x:Key="NullToVisibilityConverter"/>
    /// </Window.Resources>
    /// 
    /// <Border Visibility="{Binding CurrentSong, Converter={StaticResource NullToVisibilityConverter}}"/>
    /// 
    /// Owner: TV3 (PlayerView Engineer)
    /// </summary>
    [ValueConversion(typeof(object), typeof(Visibility))]
    public class NullToVisibilityConverter : IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null ? Visibility.Visible : Visibility.Collapsed;
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("NullToVisibilityConverter does not support ConvertBack");
        }
    }
}
