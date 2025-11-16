using System;
using System.Linq;
using System.Windows;

namespace Group03.MusicPlayerApp.Helpers
{
    public enum AppTheme
    {
        Light,
        Dark
    }

    public static class ThemeManager
    {
        public static void ApplyTheme(AppTheme theme)
        {
            if (Application.Current == null)
                return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                var dictionaries = Application.Current.Resources.MergedDictionaries;

                // remove current theme dictionary
                var currentThemeDict = dictionaries
                    .FirstOrDefault(d => d.Source != null &&
                                         d.Source.OriginalString.Contains("Themes/", StringComparison.OrdinalIgnoreCase));

                if (currentThemeDict != null)
                {
                    dictionaries.Remove(currentThemeDict);
                }

                var source = theme == AppTheme.Dark
                    ? "Themes/DarkTheme.xaml"
                    : "Themes/LightTheme.xaml";

                dictionaries.Insert(0, new ResourceDictionary
                {
                    Source = new Uri(source, UriKind.Relative)
                });
            });
        }
    }
}
