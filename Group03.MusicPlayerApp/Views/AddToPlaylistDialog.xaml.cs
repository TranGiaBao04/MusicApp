using System.Windows;
using System.Linq;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using System;

namespace Group03.MusicPlayerApp.Views
{
    /// <summary>
    /// Dialog ?? thêm bài hát vào playlist.
    /// </summary>
    public partial class AddToPlaylistDialog : Window
    {
        private readonly ILibraryService _libraryService;
        private readonly Song _song;
        private Playlist? _selectedPlaylist;

        public AddToPlaylistDialog(ILibraryService libraryService, Song song)
        {
            InitializeComponent();

            _libraryService = libraryService;
            _song = song;

            // Hi?n th? thông tin bài hát
            SongTitleText.Text = song.Title;
            SongArtistText.Text = song.Artist;

            // Load playlists
            LoadPlaylists();

            // Subscribe to selection changed
            PlaylistsListBox.SelectionChanged += (s, e) =>
                     {
                         _selectedPlaylist = PlaylistsListBox.SelectedItem as Playlist;
                         AddButton.IsEnabled = _selectedPlaylist != null;
                     };

            // Disable Add button ban ??u
            AddButton.IsEnabled = false;
        }

        private async void LoadPlaylists()
        {
            try
            {
                var playlists = await _libraryService.GetAllPlaylistsAsync();
                PlaylistsListBox.ItemsSource = playlists;

                if (playlists.Count == 0)
                {
                    StatusText.Text = "No playlists available. Create one in the Playlist tab first.";
                }
                else
                {
                    StatusText.Text = $"Select from {playlists.Count} available playlists";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error loading playlists: {ex.Message}";
                AddButton.IsEnabled = false;
                System.Diagnostics.Debug.WriteLine($"[AddToPlaylistDialog] Load error: {ex}");
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPlaylist == null) return;

            try
            {
                AddButton.IsEnabled = false;
                StatusText.Text = "Adding song to playlist...";

                // ? DEBUG LOG
                System.Diagnostics.Debug.WriteLine(
                $"[AddToPlaylistDialog] Adding song '{_song.Title}' (ID: {_song.Id}) to playlist '{_selectedPlaylist.Name}' (ID: {_selectedPlaylist.Id})");

                await _libraryService.AddSongToPlaylistAsync(_selectedPlaylist.Id, _song);

                // ? DEBUG LOG
                System.Diagnostics.Debug.WriteLine($"[AddToPlaylistDialog] Successfully added song to playlist");

                StatusText.Text = $"? Added '{_song.Title}' to '{_selectedPlaylist.Name}'";

                // ?óng dialog sau 1 giây
                await System.Threading.Tasks.Task.Delay(1000);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                StatusText.Text = $"? Error: {ex.Message}";
                AddButton.IsEnabled = true;

                // ? DEBUG LOG
                System.Diagnostics.Debug.WriteLine($"[AddToPlaylistDialog] Error: {ex}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
