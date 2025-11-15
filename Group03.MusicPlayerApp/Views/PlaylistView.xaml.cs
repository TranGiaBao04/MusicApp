using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Helpers;

namespace Group03.MusicPlayerApp.Views
{
    /// <summary>
    /// Interaction logic for PlaylistView.xaml
    /// </summary>
    public partial class PlaylistView : UserControl
    {
        public PlaylistView()
        {
            InitializeComponent();

            // ✅ THÊM: Reload playlists khi view được hiển thị
            this.Loaded += PlaylistView_Loaded;
            this.IsVisibleChanged += PlaylistView_IsVisibleChanged;
        }

        // ✅ THÊM: Reload khi view được load lần đầu
        private async void PlaylistView_Loaded(object sender, RoutedEventArgs e)
        {
            await ReloadPlaylistsAsync();
        }

        // ✅ THÊM: Reload khi view được chuyển đến (tab switching)
        private async void PlaylistView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (this.IsVisible && e.NewValue is bool isVisible && isVisible)
            {
                await ReloadPlaylistsAsync();
            }
        }

        // ✅ THÊM: Helper method để reload playlists
        private async Task ReloadPlaylistsAsync()
        {
            if (DataContext is PlaylistViewModel viewModel)
            {
                System.Diagnostics.Debug.WriteLine("[PlaylistView] Reloading playlists...");

                // Lưu playlist đang chọn để restore sau khi reload
                var selectedPlaylistId = viewModel.SelectedPlaylist?.Id;

                // Gọi command LoadPlaylistsCommand
                if (viewModel.LoadPlaylistsCommand is Helpers.AsyncRelayCommand asyncCommand)
                {
                    await asyncCommand.ExecuteAsync(null);
                }

                // ✅ Restore playlist đã chọn nếu có
                if (selectedPlaylistId.HasValue)
                {
                    var playlistToSelect = viewModel.Playlists.FirstOrDefault(p => p.Id == selectedPlaylistId.Value);
                    if (playlistToSelect != null)
                    {
                        viewModel.SelectedPlaylist = playlistToSelect;
                        System.Diagnostics.Debug.WriteLine($"[PlaylistView] Restored selected playlist: {playlistToSelect.Name}");
                    }
                }
            }
        }

        // ✅ XỬ LÝ CLICK PLAYLIST ITEM
        private void PlaylistItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is Playlist playlist)
            {
                // Set SelectedPlaylist trong ViewModel
                if (DataContext is PlaylistViewModel viewModel)
                {
                    viewModel.SelectedPlaylist = playlist;
                }
            }
        }

        /// <summary>
        /// Xử lý double-click để phát bài hát từ playlist.
        /// </summary>
        private void SongItem_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && sender is Border border && border.Tag is Song song)
            {
                var viewModel = DataContext as PlaylistViewModel;
                if (viewModel?.PlaySongCommand?.CanExecute(song) == true)
                {
                    viewModel.PlaySongCommand.Execute(song);
                    System.Diagnostics.Debug.WriteLine($"[PlaylistView] Double-clicked to play: {song.Title}");
                }
                e.Handled = true;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
