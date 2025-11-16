using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using System.Collections.ObjectModel;
using System.Windows;

namespace Group03.MusicPlayerApp.ViewModels
{
    /// <summary>
    /// ViewModel cho PlayerView - điều khiển giao diện phát nhạc.
    /// Chịu trách nhiệm: UI logic cho Play/Pause/Stop, hiển thị bài hát, thanh tiến trình, volume.
    /// Owner: TV3 (PlayerView Engineer)
    /// 
    /// Dependencies:
    /// - IAudioPlayerService (TV2): Điều khiển playback engine
    /// - IPlaybackLogicService (TV1): Quản lý queue và Next/Previous
    /// </summary>
    public class PlayerViewModel : ViewModelBase
    {
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly IPlaybackLogicService _playbackLogicService;
        private readonly IAnalyticsService _analyticsService;
        private readonly ILibraryService _libraryService; // ADDED

        private Song? _currentSong;
        private bool _isPlaying;
        private TimeSpan _currentPosition;
        private TimeSpan _duration;
        private double _volume = 0.5; // Mặc định 50%
        private double _volumeBeforeMute = 0.5; // Lưu volume trước khi mute
        private bool _isMuted = false;
        private bool _isPositionChanging; // Ngăn loop khi kéo slider

        // Keep Visualizer from main branch
        public VisualizerViewModel Visualizer { get; }

        // NEW: ObservableCollection để binding trong InlinePlayQueue (keep local)
        private readonly ObservableCollection<Song> _queueItems = new();
        public ObservableCollection<Song> QueueItems => _queueItems;


        /// <summary>
        /// Bài hát đang phát phát hiện tại.
        /// </summary>
        /// 
        public Song? CurrentSong
        {
            get => _currentSong;
            set
            {
                if (SetProperty(ref _currentSong, value))
                {
                    //  Force update trên UI thread
                    System.Windows.Application.Current?.Dispatcher.Invoke(() =>
                    {
                        OnPropertyChanged(nameof(CurrentSong));
                        OnPropertyChanged(nameof(CurrentSongTitle));
                        OnPropertyChanged(nameof(CurrentSongArtist));

                        // Refresh commands
                        CommandManager.InvalidateRequerySuggested();
                    });

                    System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] CurrentSong UI update - Title: '{CurrentSongTitle}', Artist: '{CurrentSongArtist}'");
                }
            }
        }

        /// <summary>
        /// Tên bài hát hiện tại (helper property cho binding).
        /// </summary>
        public string CurrentSongTitle
        {
            get => CurrentSong?.Title ?? "No song playing";
        }


        /// <summary>
        /// Nghệ sĩ bài hát hiện tại (helper property cho binding).
        /// </summary>
        public string CurrentSongArtist
        {
            get => CurrentSong?.Artist ?? "Select a song from library";
        }

        /// <summary>
        /// Trạng thái đang phát nhạc.
        /// </summary>
        /// 
        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                if (SetProperty(ref _isPlaying, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        /// <summary>
        /// Vị trí hiện tại trong bài hát (dùng cho slider).
        /// </summary>
        /// 
        public TimeSpan CurrentPosition
        {
            get => _currentPosition;
            set
            {
                // Luôn update _currentPosition
                if (SetProperty(ref _currentPosition, value))
                {
                    // Chỉ seek khi KHÔNG đang trong quá trình event update
                    // (tức là user đang thay đổi giá trị)
                    _audioPlayerService.Position = value;
                }
            }
        }

        /// <summary>
        /// Tổng thời lượng bài hát.
        /// </summary>
        public TimeSpan Duration
        {
            get => _duration;
            private set => SetProperty(ref _duration, value);
        }

        /// <summary>
        /// Âm lượng từ 0.0 (im lặng) đến 1.0 (max).
        /// </summary>
        public double Volume
        {
            get => _volume;
            set
            {
                // Clamp giá trị từ 0 đến 1
                var clampedValue = Math.Clamp(value, 0.0, 1.0);

                if (SetProperty(ref _volume, clampedValue))
                {
                    _audioPlayerService.Volume = (float)clampedValue;

                    // Nếu volume > 0 và đang mute → tự động unmute
                    if (clampedValue > 0 && _isMuted)
                    {
                        _isMuted = false;
                        OnPropertyChanged(nameof(IsMuted));
                    }

                    // Nếu volume = 0 → set mute
                    if (clampedValue == 0)
                    {
                        _isMuted = true;
                        OnPropertyChanged(nameof(IsMuted));
                    }
                }
            }
        }

        /// <summary>
        /// Trạng thái mute/unmute.
        /// </summary>
        public bool IsMuted
        {
            get => _isMuted;
            set
            {
                if (SetProperty(ref _isMuted, value))
                {
                    // Không cần set volume ở đây, MuteCommand sẽ xử lý
                }
            }
        }

        /// <summary>
        /// CurrentPosition dạng double để binding với Slider (yêu cầu double).
        /// </summary>
        public double CurrentPositionSeconds
        {
            get => CurrentPosition.TotalSeconds;
            set
            {
                CurrentPosition = TimeSpan.FromSeconds(value);
            }
        }

        /// <summary>
        /// Duration dạng double để binding với Slider.Maximum.
        /// </summary>
        public double DurationSeconds => Duration.TotalSeconds;

        // COMMANDS 

        /// <summary>
        /// Command để Play/Pause. Chỉ enable khi có bài hát.
        /// </summary>
        public ICommand PlayPauseCommand { get; }

        /// <summary>
        /// Command để Stop. Chỉ enable khi đang phát.
        /// </summary>
        public ICommand StopCommand { get; }

        /// <summary>
        /// Command để chuyển bài tiếp theo.
        /// </summary>
        public ICommand NextCommand { get; }

        /// <summary>
        /// Command để chuyển bài trước đó.
        /// </summary>
        public ICommand PreviousCommand { get; }

        /// <summary>
        /// Command để toggle mute/unmute.
        /// </summary>
        public ICommand MuteCommand { get; }

        /// <summary>
        /// Command để bật/tắt Shuffle.
        /// </summary>
        public ICommand ShuffleCommand { get; }

        /// <summary>
        /// Command để chuyển đổi chế độ Repeat.
        /// </summary>
        public ICommand RepeatCommand { get; }

        /// <summary>
        /// Command to remove a song from the play queue (used by InlinePlayQueue menu).
        /// </summary>
        public ICommand RemoveFromQueueCommand { get; } // ADDED

        /// <summary>
        /// Command to open AddToPlaylist dialog for a song (used by InlinePlayQueue menu).
        /// </summary>
        public ICommand AddToPlaylistCommand { get; } // ADDED

        /// <summary>
        /// Command to clear the entire play queue (used by InlinePlayQueue menu).
        /// </summary>
        public ICommand ClearQueueCommand { get; } // ADDED

        /// <summary>
        /// Command to play a specific song from the queue (used by InlinePlayQueue menu).
        /// </summary>
        public ICommand PlayQueueItemCommand { get; } // ADDED

        /// <summary>
        /// Command to play/pause a specific queue item (used by per-item play button).
        /// </summary>
        public ICommand PlayPauseQueueItemCommand { get; } // ADDED

        /// <summary>
        /// Command to create a new playlist from the current queue.
        /// </summary>
        public ICommand CreatePlaylistFromQueueCommand { get; } // ADDED

        /// <summary>
        /// Trạng thái Shuffle đang bật hay tắt.
        /// </summary>
        private bool _isShuffleEnabled;
        public bool IsShuffleEnabled
        {
            get => _isShuffleEnabled;
            set => SetProperty(ref _isShuffleEnabled, value);
        }

        /// <summary>
        /// Chế độ Repeat hiện tại.
        /// </summary>
        private RepeatMode _currentRepeatMode = RepeatMode.None;
        public RepeatMode CurrentRepeatMode
        {
            get => _currentRepeatMode;
            set => SetProperty(ref _currentRepeatMode, value);
        }

        /// <summary>
        /// Icon cho Repeat button (hiển thị khác nhau theo mode).
        /// </summary>
        public string RepeatIcon
        {
            get
            {
                return CurrentRepeatMode switch
                {
                    RepeatMode.None => "🔁",       // Repeat off
                    RepeatMode.RepeatAll => "🔁",  // Repeat all (highlighted)
                    RepeatMode.RepeatOne => "🔂",  // Repeat one
                    _ => "🔁"
                };
            }
        }

        // Constructor

        public PlayerViewModel(
            IAudioPlayerService audioService,
            IPlaybackLogicService playbackLogicService,
            IAnalyticsService analyticsService,
            VisualizerViewModel visualizerViewModel,
            ILibraryService libraryService) // combined: keep visualizer + library
        {
            _audioPlayerService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _playbackLogicService = playbackLogicService ?? throw new ArgumentNullException(nameof(playbackLogicService));
            _analyticsService = analyticsService ?? throw new ArgumentNullException(nameof(analyticsService));
            _libraryService = libraryService ?? throw new ArgumentNullException(nameof(libraryService));

            Visualizer = visualizerViewModel ?? throw new ArgumentNullException(nameof(visualizerViewModel));

            // Subscribe to audio service events
            _audioPlayerService.PositionChanged += OnPositionChanged;
            _audioPlayerService.PlaybackFinished += OnPlaybackFinished;

            // Initialize commands
            PlayPauseCommand = new RelayCommand(
                execute: PlayPause,
                canExecute: () => CurrentSong != null);

            StopCommand = new RelayCommand(
                execute: Stop,
                canExecute: () => IsPlaying);

            NextCommand = new RelayCommand(
                execute: PlayNext,
                canExecute: () => _playbackLogicService.Queue?.Count > 0);

            PreviousCommand = new RelayCommand(
                execute: PlayPrevious,
                canExecute: () => _playbackLogicService.Queue?.Count > 0);

            MuteCommand = new RelayCommand(
                execute: ToggleMute);

            ShuffleCommand = new RelayCommand(
                execute: ToggleShuffle);

            RepeatCommand = new RelayCommand(
                execute: CycleRepeatMode);

            // ADDED: queue manipulation commands
            RemoveFromQueueCommand = new RelayCommand<Song>(RemoveFromQueue);
            AddToPlaylistCommand = new RelayCommand<Song>(AddToPlaylist);
            PlayQueueItemCommand = new RelayCommand<Song>(async (s) => await PlayQueueItemAsync(s));
            PlayPauseQueueItemCommand = new RelayCommand<Song>(async (s) => await PlayOrToggleQueueItemAsync(s));
            ClearQueueCommand = new RelayCommand(ClearQueue, () => _playbackLogicService?.Queue?.Count > 0);
            CreatePlaylistFromQueueCommand = new RelayCommand(CreatePlaylistFromQueue);

            // Set initial volume
            _audioPlayerService.Volume = (float)_volume;

            // Initialize queue items from playback service
            RefreshQueue();

            // ✅✅ THÊM: Force initial command state check
            CommandManager.InvalidateRequerySuggested();
        }

        // NEW: Refresh the exposed QueueItems collection from playback logic service
        public void RefreshQueue()
        {
            try
            {
                Application.Current?.Dispatcher.Invoke(() =>
                {
                    _queueItems.Clear();
                    var src = _playbackLogicService?.Queue;
                    if (src != null)
                    {
                        foreach (var s in src)
                        {
                            _queueItems.Add(s);
                        }
                    }

                    OnPropertyChanged(nameof(QueueItems));
                });

                // Ensure UI commands re-evaluate (e.g., ClearQueueCommand CanExecute)
                System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] RefreshQueue error: {ex}");
            }
        }

        // Clear entire play queue
        private void ClearQueue()
        {
            try
            {
                // Use service method to set empty queue if available
                _playbackLogicService.SetQueue(new System.Collections.Generic.List<Song>());

                // Stop playback and reset current song/position
                Stop();

                // Refresh UI view of queue
                RefreshQueue();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] ClearQueue error: {ex}");
            }
        }

        // PUBLIC helper to play a queue item (used by InlinePlayQueue code-behind)
        public async Task PlayQueueItemAsync(Song song)
        {
            if (song == null) return;

            try
            {
                if (_playbackLogicService.Queue == null || !_playbackLogicService.Queue.Any())
                {
                    // nothing — keep behavior: play the single song directly
                    await LoadAndPlaySongAsync(song);
                    return;
                }

                // Set current song in playback logic
                _playbackLogicService.SetCurrentSong(song);

                // Load and play via PlayerViewModel
                await LoadAndPlaySongAsync(song);

                // Ensure UI queue is up-to-date
                RefreshQueue();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] PlayQueueItemAsync error: {ex}");
            }
        }

        // Play the song if it's different, or toggle play/pause if it's the current song
        private async Task PlayOrToggleQueueItemAsync(Song song)
        {
            if (song == null) return;

            try
            {
                // If the selected song is the currently loaded song, toggle play/pause
                if (CurrentSong != null && CurrentSong.Id == song.Id)
                {
                    if (IsPlaying)
                    {
                        _audioPlayerService.Pause();
                        IsPlaying = false;
                    }
                    else
                    {
                        _audioPlayerService.Play();
                        IsPlaying = true;
                    }

                    return;
                }

                // Otherwise play the selected queue item
                await PlayQueueItemAsync(song);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] PlayOrToggleQueueItemAsync error: {ex}");
            }
        }

        // COMMAND IMPLEMENTATIONS

        /// <summary>
        /// Toggle Play/Pause.
        /// </summary>
        private void PlayPause()
        {
            if (IsPlaying)
            {
                _audioPlayerService.Pause();
                IsPlaying = false;
            }
            else
            {
                _audioPlayerService.Play();
                IsPlaying = true;
            }
        }

        /// <summary>
        /// Dừng phát nhạc và reset về đầu bài.
        /// </summary>
        private void Stop()
        {
            _audioPlayerService.Stop();
            IsPlaying = false;
            CurrentPosition = TimeSpan.Zero;
        }

        /// <summary>
        /// Chuyển đến bài tiếp theo trong queue.
        /// </summary>
        private async void PlayNext()
        {
            // Lấy bài tiếp theo từ PlaybackLogicService (đã xử lý Repeat/Shuffle)
            var nextSong = _playbackLogicService.GetNextSong();

            if (nextSong != null)
            {
                await LoadAndPlaySongAsync(nextSong);
            }
            else
            {
                // Hết queue và không có Repeat → stop
                Stop();
            }
        }

        /// <summary>
        /// Quay lại bài trước đó.
        /// </summary>
        private async void PlayPrevious()
        {
            var previousSong = _playbackLogicService.GetPreviousSong();

            if (previousSong != null)
            {
                await LoadAndPlaySongAsync(previousSong);
            }
        }

        /// <summary>
        /// Toggle giữa mute và unmute.
        /// - Nếu đang unmute (volume > 0): Lưu volume hiện tại, set về 0
        /// - Nếu đang mute (volume = 0): Khôi phục volume trước đó
        /// </summary>
        private void ToggleMute()
        {
            if (_isMuted || _volume == 0)
            {
                // Unmute: Khôi phục volume trước đó
                Volume = _volumeBeforeMute > 0 ? _volumeBeforeMute : 0.5;
                IsMuted = false;
            }
            else
            {
                // Mute: Lưu volume hiện tại và set về 0
                _volumeBeforeMute = _volume;
                Volume = 0;
                IsMuted = true;
            }
        }

        /// <summary>
        /// Bật/tắt chế độ Shuffle.
        /// </summary>
        private void ToggleShuffle()
        {
            IsShuffleEnabled = !IsShuffleEnabled;

            if (IsShuffleEnabled)
            {
                // Shuffle queue hiện tại
                _playbackLogicService.Shuffle();

                // Update UI queue
                RefreshQueue();
            }
            // Note: Không cần "unshuffle" vì queue đã được shuffle rồi
            // Nếu muốn restore order: cần lưu original queue trước khi shuffle
        }

        /// <summary>
        /// Chuyển đổi giữa các chế độ Repeat: None → All → One → None.
        /// </summary>
        private void CycleRepeatMode()
        {
            CurrentRepeatMode = CurrentRepeatMode switch
            {
                RepeatMode.None => RepeatMode.RepeatAll,
                RepeatMode.RepeatAll => RepeatMode.RepeatOne,
                RepeatMode.RepeatOne => RepeatMode.None,
                _ => RepeatMode.None
            };

            // Cập nhật service
            _playbackLogicService.SetRepeatMode(CurrentRepeatMode);

            // Notify UI về icon change
            OnPropertyChanged(nameof(RepeatIcon));
        }

        // PUBLIC METHODS

        /// <summary>
        /// Load và phát một bài hát mới.
        /// Gọi từ LibraryViewModel khi user double-click bài hát.
        /// </summary>
        /// <param name="song">Bài hát cần phát</param>
        public async Task LoadAndPlaySongAsync(Song song)
        {
            if (song == null)
                throw new ArgumentNullException(nameof(song));

            //  DEBUG LOG
            System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] LoadAndPlaySongAsync called - Song: '{song.Title}' (ID: {song.Id})");

            //  FIX: UPDATE UI PROPERTIES TRƯỚC KHI LOAD FILE
            // Điều này đảm bảo UI được update ngay lập tức, không chờ file load xong
            CurrentSong = song;

            //  FIX: FORCE COMMAND MANAGER REFRESH NGAY
            // Đảm bảo tất cả Command (đặc biệt là PlayPauseCommand) được re-evaluate CanExecute
            System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                CommandManager.InvalidateRequerySuggested();
            });

            System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] CurrentSong set to: '{CurrentSong?.Title}'");
            System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] UI should now show song info and enable Play/Pause button");

            try
            {
                // Reset trước khi load bài mới
                Duration = TimeSpan.Zero;
                CurrentPosition = TimeSpan.Zero;
                OnPropertyChanged(nameof(DurationSeconds));
                OnPropertyChanged(nameof(CurrentPositionSeconds));

                // Sau đó load
                await _audioPlayerService.LoadAsync(song.FilePath);
                await Task.Delay(200); // Cho chắc
                Duration = _audioPlayerService.Duration;
                OnPropertyChanged(nameof(DurationSeconds));

                // Bắt đầu phát
                _audioPlayerService.Play();
                IsPlaying = true;

                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] Now playing: '{song.Title}' - IsPlaying: {IsPlaying}");

                //  LOG ANALYTICS: Ghi lịch sử phát và tăng PlayCount trong DB
                try
                {
                    await _analyticsService.LogPlayHistoryAsync(song.Id);
                }
                catch (Exception analyticsEx)
                {
                    // Không crash app nếu analytics lỗi, chỉ log
                    System.Diagnostics.Debug.WriteLine($"Analytics error: {analyticsEx.Message}");
                }

                // Tăng play count local (cho UI update ngay)
                song.PlayCount++;

                // Ensure queue representation is fresh
                RefreshQueue();
            }
            catch (System.IO.FileNotFoundException)
            {
                // File không tồn tại
                Helpers.DialogHelper.ShowError(
                    $"Không tìm thấy file nhạc:\n{song.FilePath}\n\nFile có thể đã bị xóa hoặc di chuyển.",
                    "File không tồn tại"
                );
                Stop();
            }
            catch (System.Runtime.InteropServices.COMException comEx)
            {
                // Lỗi codec/decoder (file format không support hoặc thiếu codec)
                Helpers.DialogHelper.ShowError(
                    $"Không thể phát file nhạc:\n{song.Title}\n\nLỗi: {comEx.Message}\n\nFile có thể bị hỏng, định dạng không được hỗ trợ, hoặc thiếu codec.",
                    "Lỗi phát nhạc"
                );
                Stop();
            }
            catch (System.InvalidOperationException invalidEx)
            {
                // Lỗi operation không hợp lệ (ví dụ: file đang được sử dụng)
                Helpers.DialogHelper.ShowError(
                    $"Không thể phát file nhạc:\n{song.Title}\n\nLỗi: {invalidEx.Message}\n\nFile có thể đang được sử dụng bởi ứng dụng khác.",
                    "Lỗi phát nhạc"
                );
                Stop();
            }
            catch (Exception ex)
            {
                // Lỗi chung
                Helpers.DialogHelper.ShowError(
                    $"Lỗi không xác định khi phát:\n{song.Title}\n\n{ex.Message}",
                    "Lỗi"
                );
                Stop();
                System.Diagnostics.Debug.WriteLine($"Error loading song: {ex}");
            }
        }

        // EVENT HANDLERS
        /// <summary>
        /// Xử lý khi vị trí phát thay đổi (từ AudioPlayerService).
        /// </summary>
        private void OnPositionChanged(object? sender, TimeSpan position)
        {
            // ⚠️ TẠM THỜI TẮT LOG NÀY để debug lyrics
            // System.Diagnostics.Debug.WriteLine($"[VM] Update {position.TotalSeconds:0.0}");
            
            // Chỉ update nếu user KHÔNG đang kéo slider
            _currentPosition = position;
            OnPropertyChanged(nameof(CurrentPosition));
            OnPropertyChanged(nameof(CurrentPositionSeconds));
        }

        /// <summary>
        /// Xử lý khi bài hát kết thúc.
        /// Tự động chuyển bài tiếp theo.
        /// </summary>
        private async void OnPlaybackFinished(object? sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("[PlayerViewModel] Playback finished - getting next song");

            IsPlaying = false;

            //  Tự động chuyển bài tiếp theo (hỗ trợ Repeat mode)
            Song nextSong = null;
            try
            {
                nextSong = _playbackLogicService.GetNextSong();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] Error while getting next song: {ex}");
            }

            if (nextSong != null)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] Auto-playing next song: '{nextSong.Title}'");
                try
                {
                    await LoadAndPlaySongAsync(nextSong);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] Error auto-playing next song: {ex}");
                    // If load/play fails, attempt to stop gracefully
                    Stop();
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[PlayerViewModel] No next song - queue finished");
                // Hết queue → reset về đầu
                CurrentPosition = TimeSpan.Zero;

                // Ensure UI updated
                Application.Current?.Dispatcher.BeginInvoke(new Action(() =>
                {
                    RefreshQueue();
                    CommandManager.InvalidateRequerySuggested();
                }));
            }
        }

        // SLIDER DRAG SUPPORT
        /// <summary>
        /// Gọi khi user bắt đầu kéo slider (PreviewMouseDown).
        /// Ngăn không cho event PositionChanged update slider.
        /// </summary>
        public void OnSliderDragStarted()
        {
            _isPositionChanging = true;
        }

        /// <summary>
        /// Gọi khi user thả slider (PreviewMouseUp).
        /// Cho phép event PositionChanged update lại.
        /// </summary>
        public void OnSliderDragCompleted()
        {
            _isPositionChanging = false;
        }

        // ADDED: remove a song from queue
        private void RemoveFromQueue(Song song)
        {
            if (song == null) return;

            try
            {
                var q = _playbackLogicService.Queue;
                if (q != null && q.Exists(s => s.Id == song.Id))
                {
                    // Remove all instances with same id
                    q.RemoveAll(s => s.Id == song.Id);

                    // If the current song was removed, ensure CurrentSong remains valid
                    if ((_playbackLogicService.CurrentSong == null || !_playbackLogicService.Queue.Contains(_playbackLogicService.CurrentSong)) && q.Count > 0)
                    {
                        _playbackLogicService.SetCurrentSong(q[0]);
                    }

                    // Refresh UI
                    RefreshQueue();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] RemoveFromQueue error: {ex}");
            }
        }

        // ADDED: open AddToPlaylistDialog similar to LibraryViewModel
        private void AddToPlaylist(Song song)
        {
            if (song == null) return;

            try
            {
                var dialog = new Views.AddToPlaylistDialog(_libraryService, song)
                {
                    Owner = Application.Current.MainWindow
                };

                bool? result = dialog.ShowDialog();

                if (result == true)
                {
                    // No status string here; keep simple
                    System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] Added '{song.Title}' to playlist via dialog");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] Error opening AddToPlaylistDialog: {ex}");
            }
        }

        private async void CreatePlaylistFromQueue()
        {
            try
            {
                var queue = _playbackLogicService?.Queue;
                if (queue == null || queue.Count == 0)
                {
                    Helpers.DialogHelper.ShowError("Queue is empty. Cannot create playlist.", "Empty Queue");
                    return;
                }

                // Ask user for playlist name via dialog
                var dialog = new Views.CreatePlaylistDialog(_libraryService)
                {
                    Owner = Application.Current.MainWindow
                };

                bool? result = dialog.ShowDialog();
                if (result != true) return;

                var name = dialog.PlaylistName;
                if (string.IsNullOrWhiteSpace(name))
                {
                    Helpers.DialogHelper.ShowError("Playlist name cannot be empty.", "Validation");
                    return;
                }

                // Create playlist via service
                var playlist = await _library_service_create_playlist(name, queue);

                // Inform user
                Helpers.DialogHelper.ShowInfo($"Created playlist '{playlist.Name}' with {queue.Count} songs.", "Playlist Created");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PlayerViewModel] CreatePlaylistFromQueue error: {ex}");
                Helpers.DialogHelper.ShowError($"Failed to create playlist: {ex.Message}", "Error");
            }
        }

        // small helper to create playlist and add songs
        private async Task<Models.Playlist> _library_service_create_playlist(string name, System.Collections.Generic.List<Song> songs)
        {
            var playlist = await _libraryService.CreatePlaylistAsync(name);
            foreach (var s in songs)
            {
                await _libraryService.AddSongToPlaylistAsync(playlist.Id, s);
            }
            return playlist;
        }
    }
}
