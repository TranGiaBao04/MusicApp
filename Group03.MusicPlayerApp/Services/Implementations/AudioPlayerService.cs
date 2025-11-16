using System;
using System.Threading.Tasks;
using System.Windows.Threading;
using Group03.MusicPlayerApp.Services.Contracts;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Implementation cho audio playback sử dụng NAudio.
    /// Owner: Thành viên 2 (Playback Engine Engineer)
    /// 
    /// Responsibilities:
    /// - Load / Play / Pause / Stop file audio (MP3/WAV).
    /// - Cập nhật PositionChanged ~100ms/lần cho UI.
    /// - Raise PlaybackFinished khi bài hát kết thúc tự nhiên.
    /// - Cung cấp FFT data cho Visualizer (GetFFTData).
    /// </summary>
    public class AudioPlayerService : IAudioPlayerService, IDisposable
    {
        // ==================== PRIVATE FIELDS ====================

        private AudioFileReader? _audioFile;
        private WaveOutEvent? _outputDevice;
        private DispatcherTimer? _positionTimer;

        // FFT support
        private readonly SampleAggregator _sampleAggregator;
        private ISampleProvider? _sampleProvider;

        private bool _disposed;

        // ==================== PROPERTIES ====================

        public bool IsPlaying => _outputDevice?.PlaybackState == PlaybackState.Playing;

        public TimeSpan Duration => _audioFile?.TotalTime ?? TimeSpan.Zero;

        public TimeSpan Position
        {
            get => _audioFile?.CurrentTime ?? TimeSpan.Zero;
            set
            {
                if (_audioFile != null)
                {
                    _audioFile.CurrentTime = value;
                }
            }
        }

        private float _volume = 0.5f;
        public float Volume
        {
            get => _volume;
            set
            {
                var clamped = Math.Clamp(value, 0f, 1f);
                if (Math.Abs(_volume - clamped) > 0.0001f)
                {
                    _volume = clamped;
                    if (_outputDevice != null)
                    {
                        _outputDevice.Volume = _volume;
                    }
                }
            }
        }

        // ==================== EVENTS ====================

        public event EventHandler<TimeSpan>? PositionChanged;
        public event EventHandler? PlaybackFinished;

        // ==================== CONSTRUCTOR ====================

        public AudioPlayerService()
        {
            _sampleAggregator = new SampleAggregator();
        }

        // ==================== PUBLIC API ====================

        public async Task LoadAsync(string filePath)
        {
            ThrowIfDisposed();

            // Dừng và dispose bài cũ nếu có
            StopInternal(disposeOutput: true, disposeFile: true);

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("filePath is null or empty", nameof(filePath));

            try
            {
                _audioFile = new AudioFileReader(filePath);

                // Wrap với sample provider để capture samples cho FFT
                _sampleAggregator.Reset();
                _sampleProvider = new SampleCapturingSampleProvider(_audioFile, _sampleAggregator);

                _outputDevice = new WaveOutEvent();
                _outputDevice.Init(_sampleProvider);
                _outputDevice.Volume = _volume;

                _outputDevice.PlaybackStopped += OnPlaybackStopped;

                StartPositionTimer();
            }
            catch
            {
                // Có lỗi => ensure clean state
                StopInternal(disposeOutput: true, disposeFile: true);
                throw;
            }

            await Task.CompletedTask;
        }

        public void Play()
        {
            ThrowIfDisposed();

            if (_outputDevice == null)
                return;

            _outputDevice.Play();
            _positionTimer?.Start();
        }

        public void Pause()
        {
            ThrowIfDisposed();
            _outputDevice?.Pause();
        }

        public void Stop()
        {
            ThrowIfDisposed();
            StopInternal(disposeOutput: true, disposeFile: true);
            _sampleAggregator.Reset();
        }

        /// <summary>
        /// Trả về FFT frame mới nhất mà SampleAggregator đang giữ.
        /// Không phụ thuộc cờ FftCalculated nữa để tránh trường hợp UI tick lệch pha.
        /// </summary>
        public float[] GetFFTData()
        {
            ThrowIfDisposed();

            if (_sampleAggregator != null &&
                _sampleAggregator.FftResult != null &&
                _sampleAggregator.FftResult.Length > 0)
            {
                return _sampleAggregator.FftResult;
            }

            // Không có dữ liệu → visualizer sẽ fade-out
            return Array.Empty<float>();
        }

        // ==================== PRIVATE HELPERS ====================

        private void StartPositionTimer()
        {
            _positionTimer?.Stop();

            var dispatcher = System.Windows.Application.Current?.Dispatcher
                             ?? Dispatcher.CurrentDispatcher;

            _positionTimer = new DispatcherTimer(
                TimeSpan.FromMilliseconds(100),
                DispatcherPriority.Background,
                (s, e) =>
                {
                    if (_audioFile != null)
                    {
                        PositionChanged?.Invoke(this, Position);
                    }
                },
                dispatcher);

            _positionTimer.Start();
        }

        private void StopInternal(bool disposeOutput, bool disposeFile)
        {
            _positionTimer?.Stop();
            _positionTimer = null;

            if (_outputDevice != null)
            {
                _outputDevice.PlaybackStopped -= OnPlaybackStopped;

                if (disposeOutput)
                {
                    try
                    {
                        _outputDevice.Stop();
                    }
                    catch
                    {
                        // ignore
                    }

                    _outputDevice.Dispose();
                    _outputDevice = null;
                }
            }

            if (disposeFile && _audioFile != null)
            {
                _audioFile.Dispose();
                _audioFile = null;
            }
        }

        private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("[AudioPlayerService] PlaybackStopped triggered");

            if (e.Exception == null && _audioFile != null)
            {
                Task.Delay(50).ContinueWith(_ =>
                {
                    try
                    {
                        if (_audioFile != null &&
                            _audioFile.CurrentTime >= _audioFile.TotalTime - TimeSpan.FromMilliseconds(100))
                        {
                            System.Diagnostics.Debug.WriteLine("[AudioPlayerService] PlaybackFinished raised ✅");
                            PlaybackFinished?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    catch
                    {
                        // ignore
                    }
                });
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(AudioPlayerService));
        }

        // ==================== SAMPLE CAPTURING PROVIDER ====================

        private class SampleCapturingSampleProvider : ISampleProvider
        {
            private readonly ISampleProvider _source;
            private readonly SampleAggregator _aggregator;

            public SampleCapturingSampleProvider(ISampleProvider source, SampleAggregator aggregator)
            {
                _source = source ?? throw new ArgumentNullException(nameof(source));
                _aggregator = aggregator ?? throw new ArgumentNullException(nameof(aggregator));
            }

            public WaveFormat WaveFormat => _source.WaveFormat;

            public int Read(float[] buffer, int offset, int count)
            {
                int samplesRead = _source.Read(buffer, offset, count);

                // Capture samples cho FFT (mix stereo -> mono nếu cần)
                for (int i = 0; i < samplesRead; i += WaveFormat.Channels)
                {
                    float sample = buffer[offset + i];

                    if (WaveFormat.Channels == 2 && i + 1 < samplesRead)
                    {
                        sample = (sample + buffer[offset + i + 1]) / 2f;
                    }

                    _aggregator.Add(sample);
                }

                return samplesRead;
            }
        }

        // ==================== DISPOSAL ====================

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            StopInternal(disposeOutput: true, disposeFile: true);
            _sampleAggregator.Reset();
        }
    }
}
