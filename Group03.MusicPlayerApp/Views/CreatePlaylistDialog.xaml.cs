using System.Windows;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Views
{
    public partial class CreatePlaylistDialog : Window
    {
        private readonly ILibraryService _libraryService;

        public string PlaylistName => NameTextBox.Text.Trim();

        public CreatePlaylistDialog(ILibraryService libraryService)
        {
            InitializeComponent();
            _libraryService = libraryService;
        }

        private async void Create_Click(object sender, RoutedEventArgs e)
        {
            var name = PlaylistName;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a playlist name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var playlist = await _libraryService.CreatePlaylistAsync(name);
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Could not create playlist: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
