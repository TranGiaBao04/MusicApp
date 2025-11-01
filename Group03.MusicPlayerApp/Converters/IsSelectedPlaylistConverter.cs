using System;
using System.Globalization;
using System.Windows.Data;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Converter ?? ki?m tra xem playlist có ph?i là playlist ?ang ???c ch?n không.
    /// Tr? v? true n?u playlist.Id == selectedPlaylist.Id
    /// </summary>
    public class IsSelectedPlaylistConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
     // values[0] = Playlist t? ItemsControl
            // values[1] = SelectedPlaylist t? PlaylistViewModel

       if (values[0] is not Playlist playlist || values[1] is not Playlist selectedPlaylist)
           return false;

            return playlist.Id == selectedPlaylist.Id && playlist.Id > 0;
        }

      public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
   }
    }
}
