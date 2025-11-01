using System;
using System.Globalization;
using System.Windows.Data;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter ?? ki?m tra xem bài hát có ph?i là bài ?ang phát không.
    /// Tr? v? true n?u song.Id == currentSong.Id
    /// </summary>
    public class IsCurrentSongConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // values[0] = Song t? ItemsControl
            // values[1] = CurrentSong t? PlayerViewModel

            if (values[0] is not Song song || values[1] is not Song currentSong)
                return false;

            return song.Id == currentSong.Id && song.Id > 0;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
