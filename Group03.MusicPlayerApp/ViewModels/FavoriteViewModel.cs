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
    /// ViewModel cho quản lý bài hát yêu thích.
    /// </summary>
    public class FavoriteViewModel : ViewModelBase
    {
        // ==================== DEPENDENCIES ====================

        private readonly IFavoriteService _favoriteService;
        private readonly ILibraryService _libraryService; // ✅ THÊM để mở dialog
        private readonly PlayerViewModel _playerViewModel;
        private readonly IPlaybackLogicService _playbackLogicService;

        // ==================== PROPERTIES ====================

        private ObservableCollection<Song> _favoriteSongs;
        /// <summary>
        /// Danh sách bài hát yêu thích.
        /// ObservableCollection → UI tự động update khi Add/Remove
        /// </summary>
        public ObservableCollection<Song> FavoriteSongs
        {
            get => _favoriteSongs;
            set => SetProperty(ref _favoriteSongs, value);
        }

        private bool _isLoading;
        /// <summary>
        /// Đang load data từ database hay không.
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private string _statusMessage = string.Empty;
        /// <summary>
        /// Thông báo trạng thái cho user.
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

        // ==================== COMMANDS ====================

        public ICommand LoadFavoritesCommand { get; }
        public ICommand PlayAllFavoritesCommand { get; }
        public ICommand PlaySongCommand { get; }
        public ICommand PlayNextCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }
        public ICommand AddToPlaylistCommand { get; }

        // ==================== CONSTRUCTOR ====================

        public FavoriteViewModel(
       IFavoriteService favoriteService,
                ILibraryService libraryService, // ✅ THÊM
                PlayerViewModel playerViewModel,
       IPlaybackLogicService playbackLogicService)
        {
            _favoriteService = favoriteService;
            _libraryService = libraryService; // ✅ THÊM
            _playerViewModel = playerViewModel;
            _playbackLogicService = playbackLogicService;
            _favoriteSongs = new ObservableCollection<Song>();

            // Initialize commands
            LoadFavoritesCommand = new AsyncRelayCommand(LoadFavoritesAsync);
            PlayAllFavoritesCommand = new AsyncRelayCommand(
             execute: PlayAllFavoritesAsync,
      canExecute: () => FavoriteSongs.Count > 0 && !IsLoading
         );
            PlaySongCommand = new RelayCommand<Song>(PlaySong);
            PlayNextCommand = new RelayCommand<Song>(PlayNext);
            ToggleFavoriteCommand = new RelayCommand<Song>(song => ToggleFavoriteAsync(song));
            AddToPlaylistCommand = new RelayCommand<Song>(AddToPlaylist);

            // Load favorites khi khởi tạo
            _ = LoadFavoritesAsync();
        }

        // ==================== COMMAND IMPLEMENTATIONS ====================

        /// <summary>
        /// Load tất cả bài hát yêu thích từ database.
        /// </summary>
        private async Task LoadFavoritesAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Đang tải bài hát yêu thích...";

                var favorites = await _favoriteService.GetFavoriteSongsAsync();

                FavoriteSongs.Clear();
                foreach (var song in favorites)
                {
                    FavoriteSongs.Add(song);
                }

                StatusMessage = $"Đã tải {FavoriteSongs.Count} bài hát yêu thích.";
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
        /// Phát toàn bộ bài hát yêu thích.
        /// </summary>
        private async Task PlayAllFavoritesAsync()
        {
            if (FavoriteSongs.Count == 0)
            {
                StatusMessage = "Không có bài hát yêu thích nào để phát.";
                return;
            }

            try
            {
                // Set favorites làm queue
                _playbackLogicService.SetQueue(FavoriteSongs.ToList());

                // Phát bài đầu tiên
                var firstSong = FavoriteSongs[0];
                await _playerViewModel.LoadAndPlaySongAsync(firstSong);

                StatusMessage = $"🎵 Playing all favorites ({FavoriteSongs.Count} songs)";
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error playing favorites: {ex.Message}";
            }
        }

        /// <summary>
        /// Phát một bài hát cụ thể.
        /// </summary>
        private async void PlaySong(Song song)
        {
            if (song == null) return;

            try
            {
                // Set favorites làm queue
                _playbackLogicService.SetQueue(FavoriteSongs.ToList());

                // Set bài hát hiện tại trong queue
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

        /// <summary>
        /// Thêm bài hát vào play next queue.
        /// </summary>
        private void PlayNext(Song song)
        {
            if (song == null) return;

            try
            {
                // ✅ SỬA: Dùng InsertNext thay vì AddToQueue
                _playbackLogicService.InsertNext(song);
                StatusMessage = $"✅ Added to queue: {song.Title}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error adding to queue: {ex.Message}";
            }
        }

        /// <summary>
        /// Toggle trạng thái favorite (xóa khỏi favorites).
        /// </summary>
        private async void ToggleFavoriteAsync(Song song)
        {
            if (song == null) return;

            try
            {
                IsLoading = true;
                StatusMessage = $"Đang xóa '{song.Title}' khỏi favorites...";

                // Toggle favorite trong database
                var isFavorite = await _favoriteService.ToggleFavoriteAsync(song.Id);

                // Update local model
                song.IsFavorite = isFavorite;

                // Nếu không còn là favorite, xóa khỏi danh sách
                if (!isFavorite)
                {
                    FavoriteSongs.Remove(song);
                    StatusMessage = $"💔 Đã xóa '{song.Title}' khỏi favorites.";
                }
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
        /// Mở dialog để thêm bài hát vào playlist.
        /// </summary>
        private void AddToPlaylist(Song song)
        {
            if (song == null) return;

            try
            {
                // ✅ SỬA: Truyền đủ tham số cho AddToPlaylistDialog
                var dialog = new Views.AddToPlaylistDialog(_libraryService, song);
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error opening playlist dialog: {ex.Message}";
            }
        }
    }
}
