using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using Group03.MusicPlayerApp.Services.Contracts;

namespace Group03.MusicPlayerApp.ViewModels
{
    public class VisualizerViewModel : ViewModelBase
    {
        private readonly IAudioPlayerService? _audioPlayerService;
        private readonly DispatcherTimer _timer;
        private readonly Random _random;
        private bool _isPlaying;

        public ObservableCollection<int> BarHeights { get; }

        public bool IsPlaying
        {
            get => _isPlaying;
            set
            {
                if (_isPlaying != value)
                {
                    _isPlaying = value;
                    OnPropertyChanged();
                }
            }
        }

        // Constructor - Inject service (optional for mock mode)
        public VisualizerViewModel(IAudioPlayerService? audioPlayerService = null)
        {
            _audioPlayerService = audioPlayerService;
            _random = new Random();
            BarHeights = new ObservableCollection<int>();

            // 32 cột visualizer
            for (int i = 0; i < 32; i++)
            {
                BarHeights.Add(0);
            }

            // Timer 50ms (=20FPS)
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(50)
            };
            _timer.Tick += (s, e) => UpdateBars();

            //  Subscribe to audio player events để biết khi nào đang phát
            if (_audioPlayerService != null)
            {
                _audioPlayerService.PositionChanged += OnAudioPositionChanged;
            }

            // Auto-start visualizer
            StartVisualization();
        }

        // Methods
        public void StartVisualization()
        {
            if (!_timer.IsEnabled)
                _timer.Start();
        }

        public void StopVisualization()
        {
            if (_timer.IsEnabled)
            {
                _timer.Stop();
                // Reset về 0
                for (int i = 0; i < BarHeights.Count; i++)
                    BarHeights[i] = 0;
            }
        }

        private void OnAudioPositionChanged(object sender, TimeSpan position)
        {
            // Cập nhật trạng thái IsPlaying
            if (_audioPlayerService != null)
            {
                IsPlaying = _audioPlayerService.IsPlaying;
            }
        }

        private void UpdateBars()
        {
            bool isPlaying = _audioPlayerService?.IsPlaying ?? false;

            if (isPlaying && _audioPlayerService != null)
            {
                var fftData = _audioPlayerService.GetFFTData();

                if (fftData != null && fftData.Length > 0)
                {
                    // ✅ NEW APPROACH: Map theo dải tần số rõ ràng hơn
                    // FFT data: [0] = DC (bỏ qua), [1-256] = bass to treble

                    for (int i = 0; i < BarHeights.Count; i++)
                    {
                        // ✅ Cải thiện: Spread frequency range đều hơn
                        // Sử dụng exponential scale để bass (20-250Hz) và treble (2-20kHz) đều hiện

                        // Calculate frequency bin index
                        // Use power curve: y = x^2 để bass chiếm nhiều bars hơn
                        float normalizedPosition = (float)i / (BarHeights.Count - 1); // 0.0 to 1.0

                        // ✅ Quadratic mapping: bass nhiều bars, treble ít bars
                        float mappedPosition = (float)Math.Pow(normalizedPosition, 1.8);

                        // Map to FFT index (skip DC offset at index 0)
                        int fftIndex = (int)(mappedPosition * (fftData.Length / 2 - 1)) + 1;
                        fftIndex = Math.Clamp(fftIndex, 1, fftData.Length / 2 - 1);

                        // ✅ Average nearby bins để smooth hơn (giảm noise)
                        float fftValue = 0;
                        int avgRange = 3; // Average 3 bins
                        int avgCount = 0;

                        for (int offset = -avgRange; offset <= avgRange; offset++)
                        {
                            int sampleIndex = fftIndex + offset;
                            if (sampleIndex >= 0 && sampleIndex < fftData.Length)
                            {
                                fftValue += fftData[sampleIndex];
                                avgCount++;
                            }
                        }
                        fftValue /= avgCount;

                        // ✅ Scaling: Adjust multiplier để bars đủ cao
                        // FFT values are very small (0.0001 - 0.01 typically)
                        int barHeight = (int)(fftValue * 1200); // Tăng từ 800 lên 1200

                        // ✅ Dynamic range: Minimum height khi có âm thanh
                        if (barHeight > 0)
                        {
                            barHeight = Math.Max(10, barHeight); // Min 10px khi có sound
                        }

                        // Clamp to reasonable range
                        barHeight = Math.Clamp(barHeight, 0, 150);

                        // ✅ Smoother transition: blend 70% old, 30% new
                        int currentHeight = BarHeights[i];
                        int smoothHeight = (int)(currentHeight * 0.7 + barHeight * 0.3);

                        BarHeights[i] = smoothHeight;
                    }
                }
                else
                {
                    // Fallback: MOCK MODE nếu FFT data rỗng
                    for (int i = 0; i < BarHeights.Count; i++)
                    {
                        int newBarHeight = _random.Next(10, 100);
                        BarHeights[i] = newBarHeight;
                    }
                }
            }
            else
            {
                // Không phát nhạc: giảm dần về 0 (smooth fade out)
                for (int i = 0; i < BarHeights.Count; i++)
                {
                    if (BarHeights[i] > 0)
                    {
                        // Giảm 10 pixel mỗi frame (smooth fade)
                        BarHeights[i] = Math.Max(0, BarHeights[i] - 10);
                    }
                }
            }
        }
    }
}
