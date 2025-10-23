using System;
using System.Globalization;
using System.Windows.Data;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter ?? chuyển  giá trị null thành bool.
    /// - null ? false
    /// - not null ? true
    /// 
    /// Dùng ?? enable/disable controls dựa trên việc có dữ liệu hay không.
    /// 
    /// VÍ DỤ SỬ DỤNG trong XAML:
    /// <Window.Resources>
    ///     <converters:NullToBoolConverter x:Key="NullToBoolConverter"/>
    /// </Window.Resources>
    /// 
    /// <Button IsEnabled="{Binding CurrentSong, Converter={StaticResource NullToBoolConverter}}"/>
    /// 
    /// Owner: TV3 (PlayerView Engineer)
    /// </summary>
    [ValueConversion(typeof(object), typeof(bool))]
    public class NullToBoolConverter : IValueConverter
    {
        
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null;
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("NullToBoolConverter does not support ConvertBack");
        }
    }
}
