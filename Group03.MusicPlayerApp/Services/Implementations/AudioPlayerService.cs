using System;
using System.Threading.Tasks;
using System.Windows.Threading;
using NAudio.Wave;
using Group03.MusicPlayerApp.Services.Contracts;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Implementation cho audio playback sử dụng NAudio.
    /// Owner: Thành viên 2 (Playback Engine Engineer)
    /// 
    /// TODO LIST:
    /// [Giai đoạn 1] Tạo mock version để UI test được
    /// [Giai đoạn 2] Tích hợp NAudio:
    ///   - Sử dụng AudioFileReader để load MP3/WAV
    ///   - Sử dụng WaveOutEvent để phát âm thanh
    ///   - Implement timer để phát sự kiện PositionChanged mỗi 100ms
    ///   - Xử lý sự kiện PlaybackStopped để phát PlaybackFinished
    /// [Giai đoạn 3] Tối ưu: Dispose đúng cách, xử lý lỗi file không tồn tại
    /// </summary>
    public class AudioPlayerService : IAudioPlayerService
    {
        // ==================== PRIVATE FIELDS ====================
        private AudioFileReader _audioFile;
        private WaveOutEvent _outputDevice;
        private DispatcherTimer _positionTimer;
        
        // ==================== PROPERTIES ====================
        public bool IsPlaying => _outputDevice?.PlaybackState == PlaybackState.Playing;
        public TimeSpan Duration => _audioFile?.TotalTime ?? TimeSpan.Zero;
        
        public TimeSpan Position
        {
            get => _audioFile?.CurrentTime ?? TimeSpan.Zero;
            set
            {
                if (_audioFile != null)
                    _audioFile.CurrentTime = value;
            }
        }
        
        private float _volume = 0.5f;
        public float Volume
        {
            get => _volume;
            set
            {
                _volume = Math.Clamp(value, 0f, 1f);
                if (_outputDevice != null)
                    _outputDevice.Volume = _volume;
            }
        }
        
        // ==================== EVENTS ====================
        public event EventHandler<TimeSpan> PositionChanged;
        public event EventHandler PlaybackFinished;
        
        // ==================== METHODS ====================
        
        public async Task LoadAsync(string filePath)
        {
            // TODO: Implement logic
            // 1. Dừng và dispose bài cũ nếu đang phát
            // 2. Tạo AudioFileReader mới từ filePath
            // 3. Tạo WaveOutEvent và Init
            // 4. Đăng ký sự kiện PlaybackStopped
            // 5. Khởi động timer để theo dõi Position
            
            Stop(); // Dừng bài cũ
            
            _audioFile = new AudioFileReader(filePath);
            _outputDevice = new WaveOutEvent();
            _outputDevice.Init(_audioFile);
            _outputDevice.Volume = _volume;
            
            // Đăng ký sự kiện khi bài hát kết thúc
            _outputDevice.PlaybackStopped += OnPlaybackStopped;
            
            StartPositionTimer();
            
            await Task.CompletedTask;
        }
        
        public void Play()
        {
            _outputDevice?.Play();
        }
        
        public void Pause()
        {
            _outputDevice?.Pause();
        }
        
        public void Stop()
        {
            _positionTimer?.Stop();
            _outputDevice?.Stop();
            _outputDevice?.Dispose();
            _audioFile?.Dispose();
            _outputDevice = null;
            _audioFile = null;
        }
        
        public float[] GetFFTData()
        {
            // TODO: Implement FFT cho visualizer
            // Sử dụng NAudio.Dsp.FastFourierTransform
            // Trả về mảng float[1024] chứa cường độ tần số
            
            return new float[1024]; // Placeholder
        }
        
        // ==================== PRIVATE HELPERS ====================
        
        private void StartPositionTimer()
        {
            _positionTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100) // Update mỗi 100ms
            };
            _positionTimer.Tick += (s, e) =>
            {
                if (_audioFile != null && IsPlaying)
                {
                    PositionChanged?.Invoke(this, Position);
                }
            };
            _positionTimer.Start();
        }
        
        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            // Khi bài hát kết thúc tự nhiên (không phải do user Stop)
            if (_audioFile != null && _audioFile.Position >= _audioFile.Length)
            {
                PlaybackFinished?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
