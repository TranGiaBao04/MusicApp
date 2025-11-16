// Trong file: Views/MainWindow.xaml.cs
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;
using Group03.MusicPlayerApp.Views;
using Group03.MusicPlayerApp.ViewModels;
using System.Windows.Media.Animation;
using System.IO;

namespace Group03.MusicPlayerApp.Views
{
    public partial class MainWindow : Window
    {
        private ProfileView? _profileView;
        private PlaylistView? _playlistView;
        private LibraryView? _libraryView;
        private FavoriteView? _favoriteView;
        private SettingsView? _settingsView;
        private readonly PlayerViewModel _playerViewModel;
        private readonly LibraryViewModel _libraryViewModel;
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly FavoriteViewModel _favoriteViewModel;
        private readonly SettingsViewModel _settingsViewModel;
        private Button? _activeMenuButton;
        private NowPlayingView? _nowPlayingView;
        private bool _isNowPlayingVisible = false;

        // ✅ Public property for XAML binding
        public PlayerViewModel PlayerViewModel => _playerViewModel;

    public MainWindow(LibraryView libraryView,
    PlayerView playerView,
    RecentlyPlayedViewModel recentlyPlayedViewModel,
    PlayerViewModel playerViewModel,
    PlaylistView playlistView,
    LibraryViewModel libraryViewModel,
    PlaylistViewModel playlistViewModel,
    FavoriteView favoriteView,
    FavoriteViewModel favoriteViewModel,
    VisualizerViewModel visualizerViewModel,
    SettingsView settingsView,
    SettingsViewModel settingsViewModel,
    ProfileView profileView,
    ProfileViewModel profileViewModel)
        {
            InitializeComponent();

            _playerViewModel = playerViewModel;
            _libraryView = libraryView;
            _playlistView = playlistView;
            _favoriteView = favoriteView;
            _settingsView = settingsView;
            _libraryViewModel = libraryViewModel;
            _playlistViewModel = playlistViewModel;
            _favoriteViewModel = favoriteViewModel;
            _settingsViewModel = settingsViewModel;

            // ✅ Set DataContext để binding hoạt động
            this.DataContext = this;

            LibraryScrollViewer.Content = libraryView;
            PlayerViewBorder.Child = playerView;

            // Initialize NowPlayingView
            _nowPlayingView = new NowPlayingView { DataContext = playerViewModel };
            _nowPlayingView.Initialize(playerViewModel);
            _nowPlayingView.CloseRequested += (s, e) => HideNowPlayingView();

            NowPlayingOverlay.Children.Add(_nowPlayingView);

            var visualizerView = new VisualizerView { DataContext = visualizerViewModel };
            VisualizerContainer.Child = visualizerView;

            if (playerView.DataContext == null)
            {
                System.Diagnostics.Debug.WriteLine("[MainWindow] WARNING: PlayerView.DataContext is null after adding to Border! Setting to PlayerViewModel...");
                playerView.DataContext = playerViewModel;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[MainWindow] PlayerView.DataContext is OK: {playerView.DataContext.GetType().Name}");
            }

            RecentlyPlayedList.DataContext = recentlyPlayedViewModel;

            // Profile view
            _profileView = profileView;
            if (_profileView != null)
            {
                _profileView.DataContext = profileViewModel;
            }


            if (_playlistView != null)
            {
                _playlistView.DataContext = _playlistViewModel;
            }

            if (_favoriteView != null)
            {
                _favoriteView.DataContext = _favoriteViewModel;
            }

            if (_settingsView != null)
            {
                _settingsView.DataContext = _settingsViewModel;
            }

            SearchBox.DataContext = _libraryViewModel;
            Loaded += (s, e) => SetActiveMenuButton(HomeButton);

            // ✅ SUBSCRIBE: Lắng nghe khi CurrentSong thay đổi (Next/Previous)
            _playerViewModel.PropertyChanged += OnPlayerViewModelPropertyChanged;
        }

        /// <summary>
        /// ✅ Handle khi PlayerViewModel properties thay đổi
        /// </summary>
        private void OnPlayerViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // Khi CurrentSong thay đổi (Next/Previous) → reload lyrics
            if (e.PropertyName == nameof(PlayerViewModel.CurrentSong))
            {
                // Chỉ reload nếu NowPlayingView đang hiển thị
                if (_isNowPlayingVisible && _nowPlayingView != null)
                {
                    LoadLyricsForCurrentSong();
                    System.Diagnostics.Debug.WriteLine("[MainWindow] CurrentSong changed → reloading lyrics");
                }
            }
        }

        private void SetActiveMenuButton(Button button)
        {
            if (_activeMenuButton != null)
            {
                _activeMenuButton.Style = (Style)FindResource("InactiveMenuButtonStyle");
            }
            _activeMenuButton = button;
            if (_activeMenuButton != null)
            {
                _activeMenuButton.Style = (Style)FindResource("ActiveMenuButtonStyle");
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            if (_libraryView != null)
            {
                LibraryScrollViewer.Content = _libraryView;
            }
            SetActiveMenuButton((Button)sender);
        }

        private void FoldersButton_Click(object sender, RoutedEventArgs e)
        {
            if (_playlistView != null)
            {
                LibraryScrollViewer.Content = _playlistView;
            }
            SetActiveMenuButton((Button)sender);
        }

        private void LocalFilesButton_Click(object sender, RoutedEventArgs e)
        {
            if (_libraryViewModel?.ImportFolderCommand?.CanExecute(null) == true)
            {
                _libraryViewModel.ImportFolderCommand.Execute(null);
            }
            SetActiveMenuButton((Button)sender);
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            if (_profileView != null)
            {
                LibraryScrollViewer.Content = _profileView;
            }
            SetActiveMenuButton((Button)sender);
        }

        private void PlayQueueButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Instead of opening a separate PlayQueue window, show inline queue in center
                var inlineQueue = new InlinePlayQueue
                {
                    DataContext = _playerViewModel
                };

                // Ensure the player's queue is up-to-date
                _playerViewModel.RefreshQueue();

                LibraryScrollViewer.Content = inlineQueue;
                SetActiveMenuButton((Button)sender);
                System.Diagnostics.Debug.WriteLine("[MainWindow] Switched center content to InlinePlayQueue.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MainWindow] ❌ Failed to open InlinePlayQueue: {ex}");
            }
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            if (_settingsView != null)
            {
                LibraryScrollViewer.Content = _settingsView;
                System.Diagnostics.Debug.WriteLine("[MainWindow] Settings view loaded.");
            }
            SetActiveMenuButton((Button)sender);
        }

        private void FavoriteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_favoriteView != null)
            {
                LibraryScrollViewer.Content = _favoriteView;

                if (_favoriteViewModel?.LoadFavoritesCommand?.CanExecute(null) == true)
                {
                    _favoriteViewModel.LoadFavoritesCommand.Execute(null);
                    System.Diagnostics.Debug.WriteLine("[MainWindow] Refreshing favorites list...");
                }
            }
            SetActiveMenuButton((Button)sender);
        }

        private void PlaylistCard_Click(object sender, RoutedEventArgs e)
        {
            if (_playlistView != null)
            {
                LibraryScrollViewer.Content = _playlistView;
            }
            SetActiveMenuButton(FoldersButton);
        }

        private void FavoriteCard_Click(object sender, RoutedEventArgs e)
        {
            if (_favoriteView != null)
            {
                LibraryScrollViewer.Content = _favoriteView;

                if (_favoriteViewModel?.LoadFavoritesCommand?.CanExecute(null) == true)
                {
                    _favoriteViewModel.LoadFavoritesCommand.Execute(null);
                    System.Diagnostics.Debug.WriteLine("[MainWindow] Refreshing favorites from card click...");
                }
            }

            SetActiveMenuButton(FavoriteButton);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && !(e.OriginalSource is System.Windows.Controls.TextBox))
            {
                if (_playerViewModel.PlayPauseCommand.CanExecute(null))
                {
                    _playerViewModel.PlayPauseCommand.Execute(null);
                    e.Handled = true;
                }
            }

            if (e.Key == Key.Right && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (_playerViewModel.NextCommand.CanExecute(null))
                {
                    _playerViewModel.NextCommand.Execute(null);
                    e.Handled = true;
                }
            }

            if (e.Key == Key.Left && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (_playerViewModel.PreviousCommand.CanExecute(null))
                {
                    _playerViewModel.PreviousCommand.Execute(null);
                    e.Handled = true;
                }
            }

            if (e.Key == Key.Up && Keyboard.Modifiers == ModifierKeys.Control)
            {
                _playerViewModel.Volume = Math.Min(1.0, _playerViewModel.Volume + 0.1);
                e.Handled = true;
            }

            if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.Control)
            {
                _playerViewModel.Volume = Math.Max(0.0, _playerViewModel.Volume - 0.1);
                e.Handled = true;
            }

            if (e.Key == Key.M && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (_playerViewModel.MuteCommand.CanExecute(null))
                {
                    _playerViewModel.MuteCommand.Execute(null);
                    e.Handled = true;
                }
            }

            if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (_playerViewModel.ShuffleCommand.CanExecute(null))
                {
                    _playerViewModel.ShuffleCommand.Execute(null);
                    e.Handled = true;
                }
            }

            if (e.Key == Key.R && Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (_playerViewModel.RepeatCommand.CanExecute(null))
                {
                    _playerViewModel.RepeatCommand.Execute(null);
                    e.Handled = true;
                }
            }
        }

        /// <summary>
        /// Hiển thị NowPlayingView với animation slide up
        /// </summary>
        public void ShowNowPlayingView()
        {
            if (_isNowPlayingVisible) return;

            _isNowPlayingVisible = true;
            NowPlayingOverlay.Visibility = Visibility.Visible;

            //  Load lyrics cho bài hát hiện tại
            LoadLyricsForCurrentSong();

            // Slide up animation
            var slideUp = new DoubleAnimation
            {
                From = ActualHeight,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            OverlayTransform.BeginAnimation(TranslateTransform.YProperty, slideUp);
        }

        /// <summary>
        /// Ẩn NowPlayingView với animation slide down
        /// </summary>
        public void HideNowPlayingView()
        {
            if (!_isNowPlayingVisible) return;

            _nowPlayingView?.StopLyricsSync();

            // Slide down animation
            var slideDown = new DoubleAnimation
            {
                From = 0,
                To = ActualHeight,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            slideDown.Completed += (s, e) =>
            {
                NowPlayingOverlay.Visibility = Visibility.Collapsed;
                _isNowPlayingVisible = false;
            };

            OverlayTransform.BeginAnimation(TranslateTransform.YProperty, slideDown);
        }

        /// <summary>
        /// Toggle NowPlayingView
        /// </summary>
        public void ToggleNowPlayingView()
        {
            if (_isNowPlayingVisible)
                HideNowPlayingView();
            else
                ShowNowPlayingView();
        }

        private void LoadLyricsForCurrentSong()
        {
            if (_nowPlayingView == null || _playerViewModel.CurrentSong == null)
            {
                System.Diagnostics.Debug.WriteLine("[MainWindow] ❌ Cannot load lyrics: NowPlayingView or CurrentSong is null");
                return;
            }

            _nowPlayingView.StopLyricsSync();

            //  OPTION 1: Lấy từ database (đã load với encoding đúng khi import)
            var currentSong = _playerViewModel.CurrentSong;

            System.Diagnostics.Debug.WriteLine($"[MainWindow] 🎵 Loading lyrics for: '{currentSong.Title}'");
            System.Diagnostics.Debug.WriteLine($"[MainWindow]    - Lyrics in DB: {(string.IsNullOrEmpty(currentSong.Lyrics) ? "NULL/EMPTY" : $"{currentSong.Lyrics.Length} chars")}");
            System.Diagnostics.Debug.WriteLine($"[MainWindow]- LyricsPath: {(string.IsNullOrEmpty(currentSong.LyricsPath) ? "NULL/EMPTY" : currentSong.LyricsPath)}");

            if (!string.IsNullOrEmpty(currentSong.Lyrics))
            {
                // Lyrics đã có trong database → dùng luôn
                _nowPlayingView.LoadLyrics(currentSong.Lyrics);
                System.Diagnostics.Debug.WriteLine($"[MainWindow] ✅ Loaded lyrics from DATABASE ({currentSong.Lyrics.Length} chars)");
                System.Diagnostics.Debug.WriteLine($"[MainWindow]    First 100 chars: {currentSong.Lyrics.Substring(0, Math.Min(100, currentSong.Lyrics.Length))}");
            }
            //  OPTION 2: Nếu DB không có, thử đọc file .lrc (fallback)
            else if (!string.IsNullOrEmpty(currentSong.LyricsPath) && File.Exists(currentSong.LyricsPath))
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"[MainWindow] 🔄 Trying to load from FILE: {currentSong.LyricsPath}");

                    // Dùng logic detect encoding giống LibraryService
                    var encoding = DetectFileEncoding(currentSong.LyricsPath);
                    var lyricsText = File.ReadAllText(currentSong.LyricsPath, encoding);

                    _nowPlayingView.LoadLyrics(lyricsText);
                    System.Diagnostics.Debug.WriteLine($"[MainWindow] ✅ Loaded lyrics from FILE with {encoding.EncodingName} ({lyricsText.Length} chars)");
                    System.Diagnostics.Debug.WriteLine($"[MainWindow] First 100 chars: {lyricsText.Substring(0, Math.Min(100, lyricsText.Length))}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[MainWindow] ❌ Error reading lyrics file: {ex.Message}");
                }
            }
            // OPTION 3: Demo lyrics nếu không có gì
            else
            {
                System.Diagnostics.Debug.WriteLine("[MainWindow] ⚠️ No lyrics found → Using DEMO LYRICS");
                System.Diagnostics.Debug.WriteLine($"[MainWindow]    - Lyrics is null/empty: {string.IsNullOrEmpty(currentSong.Lyrics)}");
                System.Diagnostics.Debug.WriteLine($"[MainWindow]    - LyricsPath is null/empty: {string.IsNullOrEmpty(currentSong.LyricsPath)}");
                if (!string.IsNullOrEmpty(currentSong.LyricsPath))
                {
                    System.Diagnostics.Debug.WriteLine($"[MainWindow]    - File exists check: {File.Exists(currentSong.LyricsPath)}");
                }

                var demoLyrics = @"
[00:12.50]When the night has come
[00:17.20]And the land is dark
[00:21.50]And the moon is the only light we'll see
[00:30.00]No I won't be afraid
[00:34.80]Oh, I won't be afraid
[00:39.50]Just as long as you stand, stand by me
";
                _nowPlayingView.LoadLyrics(demoLyrics);
                System.Diagnostics.Debug.WriteLine("[MainWindow] ✅ Loaded DEMO lyrics");
            }

            // Start lyrics sync
            _nowPlayingView.StartLyricsSync();
            System.Diagnostics.Debug.WriteLine("[MainWindow] 🎬 Started lyrics sync");
        }

        /// <summary>
        /// Detect encoding của file (copy từ LibraryService để tránh dependency)
        /// </summary>
        private System.Text.Encoding DetectFileEncoding(string filePath)
        {
            // Đọc 4 bytes đầu để check BOM
            byte[] bom = new byte[4];
            using (var file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                file.Read(bom, 0, 4);
            }

            // Check BOM
            if (bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF)
                return System.Text.Encoding.UTF8;

            if (bom[0] == 0xFF && bom[1] == 0xFE)
                return System.Text.Encoding.Unicode;

            if (bom[0] == 0xFE && bom[1] == 0xFF)
                return System.Text.Encoding.BigEndianUnicode;

            // Không có BOM: thử UTF-8 và Windows-1258
            byte[] buffer = File.ReadAllBytes(filePath);

            try
            {
                var utf8Text = System.Text.Encoding.UTF8.GetString(buffer);
                if (!utf8Text.Contains("�"))
                    return System.Text.Encoding.UTF8;
            }
            catch { }

            try
            {
                return System.Text.Encoding.GetEncoding(1258); // Vietnamese
            }
            catch
            {
                return System.Text.Encoding.Default;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
