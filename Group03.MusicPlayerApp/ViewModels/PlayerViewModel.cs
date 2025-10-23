using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;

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

        private Song? _currentSong;
        private bool _isPlaying;
        private TimeSpan _currentPosition;
        private TimeSpan _duration;
        private double _volume = 0.5; // Mặc định 50%
        private double _volumeBeforeMute = 0.5; // Lưu volume trước khi mute
        private bool _isMuted = false;
        private bool _isPositionChanging; // Ngăn loop khi kéo slider

        /// <summary>
        /// Bài hát đang phát hiện tại.
        /// </summary>
        /// 
        public Song? CurrentSong
        {
            get => _currentSong;
            set
            {
                if(SetProperty(ref _currentSong, value)) 
                    {
                        // Thông báo command cập nhật trạng thái
                        CommandManager.InvalidateRequerySuggested();
                    } 
            }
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
                if(SetProperty(ref _isPlaying, value))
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
                if (_isPositionChanging)
                    return; // Đang kéo slider, không update từ event

                if (SetProperty(ref _currentPosition, value))
                {
                    // User kéo slider → seek đến vị trí mới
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

        // Constructor

        public PlayerViewModel(
            IAudioPlayerService audioService,
            IPlaybackLogicService playbackLogicService)
        {
            _audioPlayerService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            _playbackLogicService = playbackLogicService ?? throw new ArgumentNullException(nameof(playbackLogicService));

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

            // Set initial volume
            _audioPlayerService.Volume = (float)_volume;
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
            var nextSong = _playbackLogicService.GetNextSong();

            if (nextSong != null)
            {
                await LoadAndPlaySongAsync(nextSong);
            }
            else
            {
                // Hết queue → stop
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

            try
            {
                // Update UI trước
                CurrentSong = song;

                // Load file nhạc
                await _audioPlayerService.LoadAsync(song.FilePath);

                // Update duration
                Duration = _audioPlayerService.Duration;
                OnPropertyChanged(nameof(DurationSeconds));

                // Bắt đầu phát
                _audioPlayerService.Play();
                IsPlaying = true;

                // Tăng play count (optional - có thể để LibraryService làm)
                song.PlayCount++;
            }
            catch (Exception ex)
            {
                // TODO: Hiển thị error cho user (MessageBox hoặc StatusBar)
                System.Diagnostics.Debug.WriteLine($"Error loading song: {ex.Message}");
                Stop();
            }
        }

        // EVENT HANDLERS
        /// <summary>
        /// Xử lý khi vị trí phát thay đổi (từ AudioPlayerService).
        /// </summary>
        private void OnPositionChanged(object? sender, TimeSpan position)
        {
            // Chỉ update nếu user KHÔNG đang kéo slider
            if (!_isPositionChanging)
            {
                _currentPosition = position;
                OnPropertyChanged(nameof(CurrentPosition));
                OnPropertyChanged(nameof(CurrentPositionSeconds));
            }
        }

        /// <summary>
        /// Xử lý khi bài hát kết thúc.
        /// Tự động chuyển bài tiếp theo.
        /// </summary>
        private async void OnPlaybackFinished(object? sender, EventArgs e)
        {
            IsPlaying = false;

            // Tự động chuyển bài tiếp theo
            var nextSong = _playbackLogicService.GetNextSong();

            if (nextSong != null)
            {
                await LoadAndPlaySongAsync(nextSong);
            }
            else
            {
                // Hết queue → reset về đầu
                CurrentPosition = TimeSpan.Zero;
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
    }
}
