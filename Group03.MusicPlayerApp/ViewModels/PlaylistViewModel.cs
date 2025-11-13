using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Helpers;

namespace Group03.MusicPlayerApp.ViewModels
{
    /// <summary>
    /// ViewModel cho quản lý Playlist CRUD.
    /// </summary>
    public class PlaylistViewModel : ViewModelBase
    {
        // ==================== DEPENDENCIES ====================

    private readonly ILibraryService _libraryService;
    private readonly PlayerViewModel _playerViewModel;
    private readonly IPlaybackLogicService _playbackLogicService;
    private readonly IAuthService _authService;

        // ==================== PROPERTIES ====================

        private ObservableCollection<Playlist> _playlists;
        /// <summary>
        /// Danh sách tất cả playlists từ database.
        /// ObservableCollection → UI tự động update khi Add/Remove
        /// </summary>
        public ObservableCollection<Playlist> Playlists
        {
            get => _playlists;
            set => SetProperty(ref _playlists, value);
        }

    private Playlist? _selectedPlaylist;
        /// <summary>
        /// Playlist hiện đang được chọn trong UI.
        /// Nullable → có thể không chọn playlist nào
        /// </summary>
        public Playlist? SelectedPlaylist
        {
            get => _selectedPlaylist;
            set
            {
                if (SetProperty(ref _selectedPlaylist, value))
                {
                    // Khi user chọn playlist mới → raise event cho TV3
                    OnPlaylistSelected(value);

                    // Update trạng thái commands
                    CommandManager.InvalidateRequerySuggested();
                    // Update filtered song list for the selected playlist
                    UpdateSelectedPlaylistSongs();
                }
            }
        }

        private ObservableCollection<Song> _selectedPlaylistSongs;
        /// <summary>
        /// Songs in the currently selected playlist filtered by current user's Id.
        /// </summary>
        public ObservableCollection<Song> SelectedPlaylistSongs
        {
            get => _selectedPlaylistSongs;
            set => SetProperty(ref _selectedPlaylistSongs, value);
        }

        private string _newPlaylistName = string.Empty;
        /// <summary>
        /// Tên cho playlist mới (bind với TextBox).
        /// </summary>
        public string NewPlaylistName
        {
            get => _newPlaylistName;
            set
            {
                if (SetProperty(ref _newPlaylistName, value))
                {
                    //  FIX: Notify command system để re-evaluate CanExecute
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private bool _isLoading;
        /// <summary>
        /// Đang load data từ database hay không.
        /// Dùng để disable buttons khi đang xử lý.
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                {
                    // Update trạng thái commands
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private string _statusMessage = string.Empty;
        /// <summary>
        /// Thông báo trạng thái cho user (success/error).
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        /// <summary>
        /// ✅ THÊM: Expose PlayerViewModel để binding CurrentSong trong XAML
        /// </summary>
        public PlayerViewModel PlayerViewModel => _playerViewModel;
        // ==================== EVENTS ====================

        /// <summary>
        /// Event phát ra khi user chọn playlist.
        /// TV3 (Player) subscribe để nhận Songs và phát nhạc.
        /// </summary>
        public event EventHandler<Playlist?>? PlaylistSelected;

        // ==================== COMMANDS ====================

        public ICommand LoadPlaylistsCommand { get; }
        public ICommand CreatePlaylistCommand { get; }
        public ICommand DeletePlaylistCommand { get; }
        public ICommand AddSongToPlaylistCommand { get; }
        public ICommand RemoveSongFromPlaylistCommand { get; }
        public ICommand PlayPlaylistCommand { get; }
        public ICommand PlaySongCommand { get; }

        // ==================== CONSTRUCTOR ====================

        public PlaylistViewModel(
            ILibraryService libraryService,
            PlayerViewModel playerViewModel,
            IPlaybackLogicService playbackLogicService,
            IAuthService authService)
        {
            _libraryService = libraryService;
            _playerViewModel = playerViewModel;
            _playbackLogicService = playbackLogicService;
            _authService = authService;
            _playlists = new ObservableCollection<Playlist>();
            _selectedPlaylistSongs = new ObservableCollection<Song>();

            // Subscribe to current user changes to refresh filtered songs
            _authService.CurrentUserChanged += _ => UpdateSelectedPlaylistSongs();

            // Initialize commands
            LoadPlaylistsCommand = new AsyncRelayCommand(LoadPlaylistsAsync);
            CreatePlaylistCommand = new AsyncRelayCommand(
                execute: CreatePlaylistAsync,
                canExecute: () => !string.IsNullOrWhiteSpace(NewPlaylistName) && !IsLoading
            );
            DeletePlaylistCommand = new AsyncRelayCommand(
                execute: DeletePlaylistAsync,
                canExecute: () => SelectedPlaylist != null && !IsLoading
            );
            AddSongToPlaylistCommand = new RelayCommand<Song>(
                execute: song => AddSongToPlaylistAsync(song),
                canExecute: song => SelectedPlaylist != null && song != null
            );
            RemoveSongFromPlaylistCommand = new RelayCommand<Song>(
                execute: song => RemoveSongFromPlaylistAsync(song),
                canExecute: song => SelectedPlaylist != null && song != null
            );
            PlayPlaylistCommand = new AsyncRelayCommand(
                execute: PlayPlaylistAsync,
                canExecute: () => SelectedPlaylist != null && SelectedPlaylist.Songs.Count > 0
            );
            PlaySongCommand = new RelayCommand<Song>(PlaySong);

            // Load playlists khi khởi tạo
            _ = LoadPlaylistsAsync();
        }

        // ==================== COMMAND IMPLEMENTATIONS ====================

        /// <summary>
        /// Load tất cả playlists từ database.
        /// </summary>
        private async Task LoadPlaylistsAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Đang tải playlists...";

                // Gọi service (TV1 đã implement)
                var playlists = await _libraryService.GetAllPlaylistsAsync();

                // Update ObservableCollection
                // Clear + AddRange thay vì = new → giữ reference binding
                Playlists.Clear();
                foreach (var playlist in playlists)
                {
                    Playlists.Add(playlist);
                }

                StatusMessage = $"Đã tải {Playlists.Count} playlists.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Tạo playlist mới với tên từ NewPlaylistName.
        /// </summary>
        private async Task CreatePlaylistAsync()
        {
            if (string.IsNullOrWhiteSpace(NewPlaylistName))
            {
                StatusMessage = "Tên playlist không được để trống.";
                return;
            }

            try
            {
                IsLoading = true;
                StatusMessage = "Đang tạo playlist...";

                // Gọi service
                var newPlaylist = await _libraryService.CreatePlaylistAsync(NewPlaylistName);

                // Thêm vào collection → UI tự động hiển thị
                Playlists.Add(newPlaylist);

                // Clear input và chọn playlist mới
                NewPlaylistName = string.Empty;
                SelectedPlaylist = newPlaylist;

                StatusMessage = $"Đã tạo playlist '{newPlaylist.Name}'.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Xóa playlist hiện đang chọn.
        /// </summary>
        private async Task DeletePlaylistAsync()
        {
            if (SelectedPlaylist == null)
            {
                StatusMessage = "Chưa chọn playlist để xóa.";
                return;
            }

            try
            {
                IsLoading = true;
                var playlistName = SelectedPlaylist.Name;
                StatusMessage = $"Đang xóa playlist '{playlistName}'...";

                // Gọi service (TV1 đã implement)
                await _libraryService.DeletePlaylistAsync(SelectedPlaylist.Id);

                // Remove khỏi collection
                Playlists.Remove(SelectedPlaylist);
                SelectedPlaylist = null;

                StatusMessage = $"Đã xóa playlist '{playlistName}'.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Thêm bài hát vào playlist hiện đang chọn.
        /// </summary>
        private async Task AddSongToPlaylistAsync(Song song)
        {
            if (SelectedPlaylist == null || song == null)
            {
                StatusMessage = "Chưa chọn playlist hoặc bài hát.";
                return;
            }

            try
            {
                IsLoading = true;
                var playlistId = SelectedPlaylist.Id;
                StatusMessage = $"Đang thêm '{song.Title}' vào '{SelectedPlaylist.Name}'...";

                // Gọi service (TV1 đã implement)
                await _libraryService.AddSongToPlaylistAsync(playlistId, song);

                // ✅ FIX: RELOAD playlist từ database để UI update
                await ReloadSelectedPlaylistAsync(playlistId);

                StatusMessage = $"Đã thêm '{song.Title}' vào playlist.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// ✅ THÊM: Helper method để reload playlist từ database
        /// </summary>
        public async Task ReloadSelectedPlaylistAsync(int playlistId)
        {
            try
            {
                // Load lại toàn bộ playlists từ database
                var allPlaylists = await _libraryService.GetAllPlaylistsAsync();

                // Update collection
                Playlists.Clear();
                foreach (var playlist in allPlaylists)
                {
                    Playlists.Add(playlist);
                }

                // Tìm và set lại SelectedPlaylist
                var updatedPlaylist = Playlists.FirstOrDefault(p => p.Id == playlistId);
                if (updatedPlaylist != null)
                {
                    SelectedPlaylist = updatedPlaylist;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlaylistViewModel] Error reloading playlist: {ex.Message}");
            }
        }

        /// <summary>
        /// Xóa bài hát khỏi playlist hiện đang chọn.
        /// </summary>
        private async Task RemoveSongFromPlaylistAsync(Song song)
        {
            if (SelectedPlaylist == null || song == null)
            {
                StatusMessage = "Chưa chọn playlist hoặc bài hát.";
                return;
            }

            try
            {
                IsLoading = true;
                var playlistId = SelectedPlaylist.Id;
                StatusMessage = $"Đang xóa '{song.Title}' khỏi '{SelectedPlaylist.Name}'...";

                // Gọi service
                await _libraryService.RemoveSongFromPlaylistAsync(playlistId, song.Id);

                // ✅ FIX: RELOAD playlist từ database để UI update
                await ReloadSelectedPlaylistAsync(playlistId);

                StatusMessage = $"Đã xóa '{song.Title}' khỏi playlist.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Phát toàn bộ playlist.
        /// Set playlist làm queue và phát bài đầu tiên.
        /// </summary>
        private async Task PlayPlaylistAsync()
        {
            if (SelectedPlaylist == null || SelectedPlaylistSongs.Count == 0)
            {
                StatusMessage = "Playlist rỗng hoặc chưa chọn.";
                return;
            }

            try
            {
                // Set playlist (filtered) làm queue
                _playbackLogicService.SetQueue(SelectedPlaylistSongs.ToList());

                // Phát bài đầu tiên trong danh sách đã lọc
                if (SelectedPlaylistSongs.Count > 0)
                {
                    var firstSong = SelectedPlaylistSongs[0];
                    await _playerViewModel.LoadAndPlaySongAsync(firstSong);
                }

                StatusMessage = $"🎵 Playing playlist '{SelectedPlaylist.Name}' ({SelectedPlaylistSongs.Count} songs)";
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error playing playlist: {ex.Message}";
            }
        }

        /// <summary>
        /// Phát một bài hát cụ thể trong playlist.
        /// Set playlist làm queue và phát bài được chọn.
        /// </summary>
        private async void PlaySong(Song song)
        {
            if (song == null || SelectedPlaylist == null) return;

            try
            {
                // Set playlist (filtered) làm queue
                _playbackLogicService.SetQueue(SelectedPlaylistSongs.ToList());

                // ✅ FIX: Set bài hát hiện tại trong queue
                _playbackLogicService.SetCurrentSong(song);

                // Phát bài được chọn
                await _playerViewModel.LoadAndPlaySongAsync(song);

                StatusMessage = $"🎵 Playing: {song.Title} - {song.Artist}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error playing song: {ex.Message}";
            }
        }

        // ==================== HELPER METHODS ====================

        /// <summary>
        /// Raise PlaylistSelected event cho TV3 subscribe.
        /// </summary>
        private void OnPlaylistSelected(Playlist? playlist)
        {
            PlaylistSelected?.Invoke(this, playlist);
        }

        /// <summary>
        /// Update the SelectedPlaylistSongs collection by filtering the
        /// SelectedPlaylist.Songs to only those owned by the current user.
        /// </summary>
        private void UpdateSelectedPlaylistSongs()
        {
            // Ensure collection exists
            if (SelectedPlaylistSongs == null)
            {
                SelectedPlaylistSongs = new ObservableCollection<Song>();
            }

            SelectedPlaylistSongs.Clear();

            if (SelectedPlaylist == null || _authService?.CurrentUser == null)
            {
                System.Diagnostics.Debug.WriteLine("[PlaylistViewModel] UpdateSelectedPlaylistSongs: no selected playlist or no current user");
                return;
            }

            var currentUserId = _authService.CurrentUser.Id;

            System.Diagnostics.Debug.WriteLine($"[PlaylistViewModel] Filtering songs for userId={currentUserId} in playlistId={SelectedPlaylist.Id} (total songs={SelectedPlaylist.Songs.Count})");

            foreach (var song in SelectedPlaylist.Songs)
            {
                System.Diagnostics.Debug.WriteLine($"[PlaylistViewModel] Song ID={song.Id} UserProfileId={song.UserProfileId} Title='{song.Title}'");
                if (song.UserProfileId == currentUserId)
                {
                    SelectedPlaylistSongs.Add(song);
                }
            }

            System.Diagnostics.Debug.WriteLine($"[PlaylistViewModel] SelectedPlaylistSongs count={SelectedPlaylistSongs.Count}");
        }
    }
}
