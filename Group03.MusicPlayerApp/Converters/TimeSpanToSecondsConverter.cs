using System;
using System.Globalization;
using System.Windows.Data;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter để chuyển TimeSpan sang giây (double) và ngược lại.
    /// Dùng cho binding Slider thời gian trong PlayerView.
    /// 
    /// VÍ DỤ SỬ DỤNG trong XAML:
    /// <Window.Resources>
    ///     <converters:TimeSpanToSecondsConverter x:Key="TimeSpanConverter"/>
    /// </Window.Resources>
    /// 
    /// <Slider Value="{Binding Position, Converter={StaticResource TimeSpanConverter}}"
    ///         Maximum="{Binding Duration, Converter={StaticResource TimeSpanConverter}}"/>
    /// 
    /// Owner: Thành viên 3 (Player UI) hoặc Thành viên 1 (cung cấp cho team)
    /// </summary>
    [ValueConversion(typeof(TimeSpan), typeof(double))]
    public class TimeSpanToSecondsConverter : IValueConverter
    {
        /// <summary>
        /// Chuyển TimeSpan → double (giây).
        /// Dùng khi binding từ ViewModel ra XAML.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeSpan timeSpan)
            {
                return timeSpan.TotalSeconds;
            }
            return 0.0;
        }
        
        /// <summary>
        /// Chuyển double (giây) → TimeSpan.
        /// Dùng khi user kéo slider, cần update lại Position trong ViewModel.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double seconds)
            {
                return TimeSpan.FromSeconds(seconds);
            }
            return TimeSpan.Zero;
        }
    }
}
