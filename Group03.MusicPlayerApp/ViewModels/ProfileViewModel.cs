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

namespace Group03.MusicPlayerApp.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private readonly IAuthService _authService;
    private readonly ILibraryService _libraryService;
    private readonly IServiceProvider _serviceProvider;
    private readonly PlayerViewModel _playerViewModel;
    private readonly IPlaybackLogicService _playbackLogicService;

        public event PropertyChangedEventHandler? PropertyChanged;

        private string _displayName = string.Empty;
        private string _email = string.Empty;
        private string _bio = string.Empty;
        private int _totalSongs;
        private int _totalPlaylists;
        private int _totalListeningHours;
        private string _username = string.Empty;

    public ObservableCollection<Song> UserSongs { get; }
    public ObservableCollection<Playlist> UserPlaylists { get; }

    public ICommand PlaySongCommand { get; }
    public ICommand LogoutCommand { get; }

        public ProfileViewModel(IAuthService authService, ILibraryService libraryService, IServiceProvider serviceProvider,
            PlayerViewModel playerViewModel, IPlaybackLogicService playbackLogicService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _libraryService = libraryService ?? throw new ArgumentNullException(nameof(libraryService));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _playerViewModel = playerViewModel ?? throw new ArgumentNullException(nameof(playerViewModel));
            _playbackLogicService = playbackLogicService ?? throw new ArgumentNullException(nameof(playbackLogicService));

            // Commands
            PlaySongCommand = new RelayCommand<Song>(PlaySong);
            LogoutCommand = new Helpers.AsyncRelayCommand(async () => await LogoutAsync());

            // subscribe to auth changes
            _authService.CurrentUserChanged += OnCurrentUserChanged;

            UserSongs = new ObservableCollection<Song>();
            UserPlaylists = new ObservableCollection<Playlist>();

            LoadCurrentUser();
            _ = LoadUserDataAsync();
        }

        public string DisplayName { get => _displayName; set { _displayName = value; OnPropertyChanged(); } }
        public string Email { get => _email; set { _email = value; OnPropertyChanged(); } }
        public string Bio { get => _bio; set { _bio = value; OnPropertyChanged(); } }
        public int TotalSongs { get => _totalSongs; set { _totalSongs = value; OnPropertyChanged(); } }
        public int TotalPlaylists { get => _totalPlaylists; set { _totalPlaylists = value; OnPropertyChanged(); } }
        public int TotalListeningHours { get => _totalListeningHours; set { _totalListeningHours = value; OnPropertyChanged(); } }
        public string Username { get => _username; set { _username = value; OnPropertyChanged(); } }

        private void LoadCurrentUser()
        {
            var u = _authService.CurrentUser;
            if (u != null)
            {
                DisplayName = u.DisplayName;
                Username = u.Username;
                Email = u.Email;
                Bio = u.Bio;
                TotalSongs = u.TotalSongs;
                TotalPlaylists = u.TotalPlaylists;
                TotalListeningHours = u.TotalListeningHours;
            }
            else
            {
                DisplayName = "Guest";
                Username = string.Empty;
                Email = string.Empty;
                Bio = string.Empty;
                TotalSongs = 0;
                TotalPlaylists = 0;
                TotalListeningHours = 0;
            }
        }

        private async Task LoadUserDataAsync()
        {
            try
            {
                if (_authService.CurrentUser == null) return;

                var allSongs = await _libraryService.GetAllSongsAsync();
                    var currentUser = _authService.CurrentUser;
                    if (currentUser == null) return;

                    // Filter songs owned by current user
                    var userSongs = allSongs.Where(s => s.UserProfileId == currentUser.Id).ToList();

                UserSongs.Clear();
                foreach (var song in userSongs) UserSongs.Add(song);

                var allPlaylists = await _libraryService.GetAllPlaylistsAsync();
                var userPlaylists = allPlaylists.Where(p => p.Id > 0).ToList();

                UserPlaylists.Clear();
                foreach (var pl in userPlaylists) UserPlaylists.Add(pl);

                TotalPlaylists = UserPlaylists.Count;
                TotalSongs = UserSongs.Count;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] Failed to load user data: {ex.Message}");
            }
        }

        public async Task ReloadUserDataAsync() => await LoadUserDataAsync();

        /// <summary>
        /// Play a song from the profile list.
        /// Uses PlayerViewModel and PlaybackLogicService to set queue and start playback.
        /// </summary>
        /// <param name="song"></param>
        private async void PlaySong(Song song)
        {
            if (song == null) return;

            try
            {
                // set user's songs as queue
                _playbackLogicService.SetQueue(UserSongs.ToList());

                if (!_playbackLogicService.SetCurrentSong(song))
                {
                    System.Diagnostics.Debug.WriteLine("[ProfileViewModel] Could not set current song in queue");
                }

                await _playerViewModel.LoadAndPlaySongAsync(song);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProfileViewModel] Error playing song: {ex.Message}");
            }
        }

        private async void OnCurrentUserChanged(UserProfile? user)
        {
            try
            {
                LoadCurrentUser();
                await ReloadUserDataAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DEBUG] ProfileViewModel.OnCurrentUserChanged error: {ex.Message}");
            }
        }

        private async Task LogoutAsync()
        {
            try
            {
                await _authService.LogoutAsync();

                using (var scope = _serviceProvider.CreateScope())
                {
                    var loginVm = scope.ServiceProvider.GetService(typeof(LoginViewModel)) as LoginViewModel;
                    var loginDlg = scope.ServiceProvider.GetService(typeof(LoginDialog)) as Window;

                    if (loginVm == null || loginDlg == null)
                    {
                        Application.Current.Shutdown();
                        return;
                    }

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
