using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;

namespace Group03.MusicPlayerApp.ViewModels
{
    /// <summary>
    /// ViewModel cho Recently Played section trong MainWindow sidebar.
    /// </summary>
    public class RecentlyPlayedViewModel : ViewModelBase
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly PlayerViewModel _playerViewModel;

        private const int MAX_RECENT_SONGS = 5;
        private ObservableCollection<Song> _recentSongs;
        public ObservableCollection<Song> RecentSongs
        {
            get => _recentSongs;
            set => SetProperty(ref _recentSongs, value);
        }

        public ICommand PlaySongCommand { get; }
        public ICommand RefreshCommand { get; }

        public RecentlyPlayedViewModel(
          IAnalyticsService analyticsService,
         PlayerViewModel playerViewModel)
        {
            _analyticsService = analyticsService;
            _playerViewModel = playerViewModel;

            RecentSongs = new ObservableCollection<Song>();

            PlaySongCommand = new RelayCommand<Song>(PlaySong);
            RefreshCommand = new AsyncRelayCommand(LoadRecentSongsAsync);
            _playerViewModel.PropertyChanged += OnPlayerViewModelPropertyChanged;

            // Load ngay khi khởi tạo
            _ = LoadRecentSongsAsync();
        }

        private void OnPlayerViewModelPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PlayerViewModel.CurrentSong))
            {
                var currentSong = _playerViewModel.CurrentSong;
                if (currentSong != null)
                {
                    AddOrMoveToTop(currentSong);
                }
            }
        }

        private void AddOrMoveToTop(Song song)
        {
            if (song == null) return;

            // ✅ FIX: Chạy trên UI thread để tránh lỗi collection modified
            System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                try
                {
                    // Kiểm tra xem bài đã có trong list chưa (dựa vào Id hoặc FilePath)
                    var existingSong = RecentSongs.FirstOrDefault(s =>
                 s.Id == song.Id || s.FilePath == song.FilePath);

                    if (existingSong != null)
                    {
                        // ✅ Đã có → Di chuyển lên đầu
                        int currentIndex = RecentSongs.IndexOf(existingSong);
                        if (currentIndex > 0) // Chỉ move nếu không phải đã ở đầu
                        {
                            RecentSongs.Move(currentIndex, 0);
                            System.Diagnostics.Debug.WriteLine($"[RecentlyPlayed] Moved '{song.Title}' to top");
                        }
                    }
                    else
                    {
                        // ✅ Chưa có → Thêm vào đầu
                        RecentSongs.Insert(0, song);
                        System.Diagnostics.Debug.WriteLine($"[RecentlyPlayed] Added '{song.Title}' to top");

                        // ✅ Giới hạn số bài: Xóa bài cũ nhất nếu vượt quá
                        while (RecentSongs.Count > MAX_RECENT_SONGS)
                        {
                            var removed = RecentSongs[RecentSongs.Count - 1];
                            RecentSongs.RemoveAt(RecentSongs.Count - 1);
                            System.Diagnostics.Debug.WriteLine($"[RecentlyPlayed] Removed oldest song: '{removed.Title}'");
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[RecentlyPlayed] ERROR in AddOrMoveToTop: {ex.Message}");
                }
            });
        }

        private async Task LoadRecentSongsAsync()
        {
            try
            {
                var songs = await _analyticsService.GetRecentlyPlayedAsync(MAX_RECENT_SONGS);

                // ✅ FIX: Clear và Add cũng phải chạy trên UI thread
                System.Windows.Application.Current?.Dispatcher.Invoke(() =>
                 {
                     RecentSongs.Clear();
                     foreach (var song in songs)
                     {
                         RecentSongs.Add(song);
                     }
                     System.Diagnostics.Debug.WriteLine($"[RecentlyPlayed] Loaded {RecentSongs.Count} recent songs");
                 });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RecentlyPlayed] Error loading recent songs: {ex.Message}");
            }
        }

        private async void PlaySong(Song song)
        {
            if (song == null) return;
            await _playerViewModel.LoadAndPlaySongAsync(song);
        }

        public void Dispose()
        {
            if (_playerViewModel != null)
            {
                _playerViewModel.PropertyChanged -= OnPlayerViewModelPropertyChanged;
            }
        }
    }
}
