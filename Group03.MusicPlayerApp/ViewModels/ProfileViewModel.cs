using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Group03.MusicPlayerApp.Views;
using Group03.MusicPlayerApp.ViewModels;

namespace Group03.MusicPlayerApp.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private readonly IAuthService _authService;
        private readonly ILibraryService _libraryService;
        private readonly IServiceProvider _services;

        public event PropertyChangedEventHandler? PropertyChanged;

        public ProfileViewModel(IAuthService authService, ILibraryService libraryService, IServiceProvider services)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _libraryService = libraryService ?? throw new ArgumentNullException(nameof(libraryService));
            _services = services ?? throw new ArgumentNullException(nameof(services));

            LogoutCommand = new Helpers.AsyncRelayCommand(async () => await LogoutAsync());
            
            // Initialize collections
            UserSongs = new ObservableCollection<Song>();
            UserPlaylists = new ObservableCollection<Playlist>();

            LoadCurrentUser();
            _ = LoadUserDataAsync(); // Load songs and playlists asynchronously
        }

        private void LoadCurrentUser()
        {
            var u = _authService.CurrentUser;
            if (u != null)
            {
                DisplayName = u.DisplayName;
                Email = u.Email;
                Bio = u.Bio;
                TotalSongs = u.TotalSongs;
                TotalPlaylists = u.TotalPlaylists;
                TotalListeningHours = u.TotalListeningHours;
            }
            else
            {
                DisplayName = "Guest";
                Email = string.Empty;
                Bio = string.Empty;
                TotalSongs = 0;
                TotalPlaylists = 0;
                TotalListeningHours = 0;
            }
        }

    private string _displayName = string.Empty;
    public string DisplayName { get => _displayName; set { _displayName = value; OnPropertyChanged(); } }

    private string _email = string.Empty;
    public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }

    private string _bio = string.Empty;
    public string Bio { get => _bio; set { _bio = value; OnPropertyChanged(); } }

    private int _totalSongs;
    public int TotalSongs { get => _totalSongs; set { _totalSongs = value; OnPropertyChanged(); } }

    private int _totalPlaylists;
    public int TotalPlaylists { get => _totalPlaylists; set { _totalPlaylists = value; OnPropertyChanged(); } }

    private int _totalListeningHours;
    public int TotalListeningHours { get => _totalListeningHours; set { _totalListeningHours = value; OnPropertyChanged(); } }

    // Collections for user data
    public ObservableCollection<Song> UserSongs { get; set; }
    public ObservableCollection<Playlist> UserPlaylists { get; set; }

        public ICommand LogoutCommand { get; }

        private async Task LoadUserDataAsync()
        {
            try
            {
                if (_authService.CurrentUser == null) return;

                // Load user's songs
                var allSongs = await _libraryService.GetAllSongsAsync();
                var userSongs = allSongs.Where(s => s.Id > 0).ToList(); // Filter songs belonging to current user
                
                UserSongs.Clear();
                foreach (var song in userSongs)
                {
                    UserSongs.Add(song);
                }

                // Load user's playlists
                var allPlaylists = await _libraryService.GetAllPlaylistsAsync();
                var userPlaylists = allPlaylists.Where(p => p.Id > 0).ToList(); // Filter playlists belonging to current user
                
                UserPlaylists.Clear();
                foreach (var playlist in userPlaylists)
                {
                    UserPlaylists.Add(playlist);
                }

                // Cập nhật số lượng playlists
                TotalPlaylists = UserPlaylists.Count;
                TotalSongs = UserSongs.Count;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] Failed to load user data: {ex.Message}");
            }
        }

        /// <summary>
        /// ✅ THÊM: Public method để reload data từ bên ngoài
        /// </summary>
        public async Task ReloadUserDataAsync()
        {
            await LoadUserDataAsync();
        }

        private async Task LogoutAsync()
        {
            try
            {
                await _authService.LogoutAsync();

                // Show login dialog again
                var scopeFactory = (IServiceProvider)_services;
                using (var scope = ((IServiceProvider)scopeFactory).CreateScope())
                {
                    var loginVm = scope.ServiceProvider.GetService(typeof(LoginViewModel)) as LoginViewModel;
                    var loginDlg = scope.ServiceProvider.GetService(typeof(LoginDialog)) as Window;

                    if (loginVm == null || loginDlg == null)
                    {
                        // If DI not available, just exit
                        Application.Current.Shutdown();
                        return;
                    }

                    // Wire and show modal login
                    loginDlg.DataContext = loginVm;
                    loginDlg.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    loginDlg.ShowInTaskbar = false;

                    var result = loginDlg.ShowDialog();
                    if (result != true)
                    {
                        Application.Current.Shutdown();
                        return;
                    }
                }

                // After login succeeded, reload current user data
                LoadCurrentUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Logout error: {ex.Message}", "Logout", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
