using System;
using System.Globalization;
using System.Windows.Data;

namespace Group03.MusicPlayerApp.Converters
{
    // MultiValueConverter: values[0] = currentSongId (int?) or null
    // values[1] = isPlaying (bool)
    // values[2] = itemSongId (int)
    public class PlayPauseIconConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                object currentSongObj = values.Length > 0 ? values[0] : null;
                object isPlayingObj = values.Length > 1 ? values[1] : null;
                object itemIdObj = values.Length > 2 ? values[2] : null;

                int? currentId = null;
                if (currentSongObj is int idVal) currentId = idVal;
                else if (currentSongObj is long l) currentId = (int)l;
                else if (currentSongObj != null)
                {
                    // try to read property Id via reflection
                    var prop = currentSongObj.GetType().GetProperty("Id");
                    if (prop != null)
                    {
                        var v = prop.GetValue(currentSongObj);
                        if (v is int vi) currentId = vi;
                    }
                }

                bool isPlaying = false;
                if (isPlayingObj is bool b) isPlaying = b;

                int itemId = -1;
                if (itemIdObj is int ii) itemId = ii;
                else if (itemIdObj is long li) itemId = (int)li;

                if (currentId.HasValue && currentId.Value == itemId && isPlaying)
                    return "?"; // pause

                return "?"; // play
            }
            catch
            {
                return "?";
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
