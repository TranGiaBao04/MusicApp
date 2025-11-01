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

            // 32 cá»t visualizer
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

            //  Subscribe to audio player events Äá» biáº¿t khi nÃ o Äang phÃ¡t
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
                // Reset vá» 0
                for (int i = 0; i < BarHeights.Count; i++)
                    BarHeights[i] = 0;
            }
        }

        private void OnAudioPositionChanged(object sender, TimeSpan position)
        {
            // Cáº­p nháº­t tráº¡ng thÃ¡i IsPlaying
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
                    // â NEW APPROACH: Map theo dáº£i táº§n sá» rÃµ rÃ ng hÆ¡n
                    // FFT data: [0] = DC (bá» qua), [1-256] = bass to treble

                    for (int i = 0; i < BarHeights.Count; i++)
                    {
                        // â Cáº£i thiá»n: Spread frequency range Äá»u hÆ¡n
                        // Sá»­ dá»¥ng exponential scale Äá» bass (20-250Hz) vÃ  treble (2-20kHz) Äá»u hiá»n

                        // Calculate frequency bin index
                        // Use power curve: y = x^2 Äá» bass chiáº¿m nhiá»u bars hÆ¡n
                        float normalizedPosition = (float)i / (BarHeights.Count - 1); // 0.0 to 1.0

                        // â Quadratic mapping: bass nhiá»u bars, treble Ã­t bars
                        float mappedPosition = (float)Math.Pow(normalizedPosition, 1.8);

                        // Map to FFT index (skip DC offset at index 0)
                        int fftIndex = (int)(mappedPosition * (fftData.Length / 2 - 1)) + 1;
                        fftIndex = Math.Clamp(fftIndex, 1, fftData.Length / 2 - 1);

                        // â Average nearby bins Äá» smooth hÆ¡n (giáº£m noise)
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

                        // â Scaling: Adjust multiplier Äá» bars Äá»§ cao
                        // FFT values are very small (0.0001 - 0.01 typically)
                        int barHeight = (int)(fftValue * 1200); // TÄng tá»« 800 lÃªn 1200

                        // â Dynamic range: Minimum height khi cÃ³ Ã¢m thanh
                        if (barHeight > 0)
                        {
                            barHeight = Math.Max(10, barHeight); // Min 10px khi cÃ³ sound
                        }

                        // Clamp to reasonable range
                        barHeight = Math.Clamp(barHeight, 0, 150);

                        // â Smoother transition: blend 70% old, 30% new
                        int currentHeight = BarHeights[i];
                        int smoothHeight = (int)(currentHeight * 0.7 + barHeight * 0.3);

                        BarHeights[i] = smoothHeight;
                    }
                }
                else
                {
                    // Fallback: MOCK MODE náº¿u FFT data rá»ng
                    for (int i = 0; i < BarHeights.Count; i++)
                    {
                        int newBarHeight = _random.Next(10, 100);
                        BarHeights[i] = newBarHeight;
                    }
                }
            }
            else
            {
                // KhÃ´ng phÃ¡t nháº¡c: giáº£m dáº§n vá» 0 (smooth fade out)
                for (int i = 0; i < BarHeights.Count; i++)
                {
                    if (BarHeights[i] > 0)
                    {
                        // Giáº£m 10 pixel má»i frame (smooth fade)
                        BarHeights[i] = Math.Max(0, BarHeights[i] - 10);
                    }
                }
            }
        }
    }
}
