using System;
using System.Threading.Tasks;
using System.Windows.Threading;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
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

        // ✅ THÊM: FFT support
        private SampleAggregator _sampleAggregator;
        private ISampleProvider _sampleProvider;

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

        // ==================== CONSTRUCTOR ====================
        public AudioPlayerService()
        {
            _sampleAggregator = new SampleAggregator();
        }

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

            // ✅ THÊM: Wrap với custom sample provider để capture samples cho FFT
            _sampleProvider = new SampleCapturingSampleProvider(_audioFile, _sampleAggregator);

            _outputDevice = new WaveOutEvent();
            _outputDevice.Init(_sampleProvider); // ← Init với sample provider thay vì audioFile trực tiếp
            _outputDevice.Volume = _volume;

            // Đăng ký sự kiện khi bài hát kết thúc
            _outputDevice.PlaybackStopped += OnPlaybackStopped;

            StartPositionTimer();

            await Task.CompletedTask;
        }

        public void Play()
        {
            _outputDevice?.Play();
            _positionTimer?.Start();
        }

        public void Pause()
        {
            _outputDevice?.Pause();
        }

        public void Stop()
        {
            _positionTimer?.Stop();

            if (_outputDevice != null)
            {
                _outputDevice.Stop();
                _outputDevice.PlaybackStopped -= OnPlaybackStopped;
                _outputDevice.Dispose();
                _outputDevice = null;
            }

            _audioFile?.Dispose();
            _audioFile = null;

            // ✅ Reset FFT
            _sampleAggregator?.Reset();
        }

        public float[] GetFFTData()
        {
            // ✅ Trả về FFT data thật từ SampleAggregator
            if (_sampleAggregator != null && _sampleAggregator.FftCalculated)
            {
                return _sampleAggregator.FftResult;
            }

            // Fallback: return empty array
            return new float[512];
        }

        // ==================== PRIVATE HELPERS ====================

        private void StartPositionTimer()
        {
            _positionTimer?.Stop();
            _positionTimer = new DispatcherTimer(
                TimeSpan.FromMilliseconds(100),
                DispatcherPriority.Background,
                (s, e) =>
                {
                    if (_audioFile != null)
                        PositionChanged?.Invoke(this, Position);
                },
                System.Windows.Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher
            );
            _positionTimer.Start();
        }

        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("[AudioPlayerService] PlaybackStopped triggered");

            // Nếu không có lỗi (e.Exception == null) và file không bị dispose bởi Stop()
            // thì có thể xem đây là playback kết thúc tự nhiên
            if (e.Exception == null && _audioFile != null)
            {
                // Đợi một chút để chắc chắn NAudio update Position cuối cùng
                Task.Delay(50).ContinueWith(_ =>
                {
                    if (_audioFile != null && _audioFile.CurrentTime >= _audioFile.TotalTime - TimeSpan.FromMilliseconds(100))
                    {
                        System.Diagnostics.Debug.WriteLine("[AudioPlayerService] PlaybackFinished raised ✅");
                        PlaybackFinished?.Invoke(this, EventArgs.Empty);
                    }
                });
            }
        }

        // ✅ THÊM: Custom sample provider để capture samples
        private class SampleCapturingSampleProvider : ISampleProvider
        {
            private readonly ISampleProvider _source;
            private readonly SampleAggregator _aggregator;

            public WaveFormat WaveFormat => _source.WaveFormat;

            public SampleCapturingSampleProvider(ISampleProvider source, SampleAggregator aggregator)
            {
                _source = source;
                _aggregator = aggregator;
            }

            public int Read(float[] buffer, int offset, int count)
            {
                int samplesRead = _source.Read(buffer, offset, count);

                // Capture samples cho FFT (lấy trung bình stereo nếu có)
                for (int i = 0; i < samplesRead; i += WaveFormat.Channels)
                {
                    float sample = buffer[offset + i];

                    // Nếu stereo, lấy trung bình left + right
                    if (WaveFormat.Channels == 2 && i + 1 < samplesRead)
                    {
                        sample = (sample + buffer[offset + i + 1]) / 2f;
                    }

                    _aggregator.Add(sample);
                }

                return samplesRead;
            }
        }
    }
}
