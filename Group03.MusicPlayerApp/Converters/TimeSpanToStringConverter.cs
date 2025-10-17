using System;
using System.Globalization;
using System.Windows.Data;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter để format TimeSpan thành string dạng "mm:ss".
    /// Dùng để hiển thị thời gian dễ đọc trong UI.
    /// 
    /// VÍ DỤ SỬ DỤNG trong XAML:
    /// <TextBlock Text="{Binding Position, Converter={StaticResource TimeSpanFormatConverter}}"/>
    /// 
    /// Kết quả: "03:45" (3 phút 45 giây)
    /// 
    /// Owner: Thành viên 3 (Player UI)
    /// </summary>
    [ValueConversion(typeof(TimeSpan), typeof(string))]
    public class TimeSpanToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is TimeSpan timeSpan)
            {
                // Format: mm:ss (nếu < 1 giờ) hoặc hh:mm:ss (nếu >= 1 giờ)
                if (timeSpan.TotalHours >= 1)
                {
                    return timeSpan.ToString(@"hh\:mm\:ss");
                }
                return timeSpan.ToString(@"mm\:ss");
            }
            return "00:00";
        }
        
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("TimeSpanToStringConverter chỉ hỗ trợ one-way binding");
        }
    }
}
