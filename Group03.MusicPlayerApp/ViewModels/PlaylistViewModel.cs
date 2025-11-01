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
                }
            }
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
            IPlaybackLogicService playbackLogicService)
        {
            _libraryService = libraryService;
            _playerViewModel = playerViewModel;
            _playbackLogicService = playbackLogicService;
            _playlists = new ObservableCollection<Playlist>();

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
            if (SelectedPlaylist == null || SelectedPlaylist.Songs.Count == 0)
            {
                StatusMessage = "Playlist rỗng hoặc chưa chọn.";
                return;
            }

            try
            {
                // Set playlist làm queue
                _playbackLogicService.SetQueue(SelectedPlaylist.Songs.ToList());

                // Phát bài đầu tiên
                var firstSong = SelectedPlaylist.Songs[0];
                await _playerViewModel.LoadAndPlaySongAsync(firstSong);

                StatusMessage = $"🎵 Playing playlist '{SelectedPlaylist.Name}' ({SelectedPlaylist.Songs.Count} songs)";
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
                // Set playlist làm queue
                _playbackLogicService.SetQueue(SelectedPlaylist.Songs.ToList());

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
    }
}
