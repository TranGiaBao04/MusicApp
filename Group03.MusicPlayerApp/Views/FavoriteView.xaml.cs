using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.ViewModels;

namespace Group03.MusicPlayerApp.Views
{
    /// <summary>
    /// Interaction logic for FavoriteView.xaml
    /// </summary>
    public partial class FavoriteView : UserControl
    {
        public FavoriteView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Xử lý double-click để phát bài hát từ danh sách yêu thích.
        /// </summary>
        private void SongItem_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && sender is Border border && border.Tag is Song song)
            {
                var viewModel = DataContext as FavoriteViewModel;
                if (viewModel?.PlaySongCommand?.CanExecute(song) == true)
                {
                    viewModel.PlaySongCommand.Execute(song);
                    Debug.WriteLine($"[FavoriteView] Double-clicked to play: {song.Title}");
                }
                e.Handled = true;
            }
        }
    }
}
