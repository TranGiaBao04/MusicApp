using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Threading;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;

namespace Group03.MusicPlayerApp.ViewModels
{
    public class VisualizerViewModel : ViewModelBase
    {
        private const int BarCount = 32;
        private const int MaxBarHeight = 150;

        private readonly IAudioPlayerService? _audioPlayerService;
        private readonly AppSettings _settings;
        private readonly DispatcherTimer _timer;

        private bool _isPlaying;
        private int _sensitivity; // 0–100
        private double _syntheticPhase = 0.0;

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

        public int Sensitivity
        {
            get => _sensitivity;
            set
            {
                if (_sensitivity != value)
                {
                    _sensitivity = Math.Clamp(value, 0, 100);
                    OnPropertyChanged();
                }
            }
        }

        public VisualizerViewModel(
            IAudioPlayerService? audioPlayerService,
            AppSettings settings)
        {
            _audioPlayerService = audioPlayerService;
            _settings = settings;

            BarHeights = new ObservableCollection<int>();
            for (int i = 0; i < BarCount; i++)
                BarHeights.Add(0);

            Sensitivity = _settings.VisualizerSensitivity;
            _settings.PropertyChanged += OnSettingsChanged;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(50)
            };
            _timer.Tick += (s, e) => UpdateBars();

            if (_audioPlayerService != null)
            {
                _audioPlayerService.PositionChanged += OnAudioPositionChanged;
            }

            StartVisualization();
        }

        private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AppSettings.VisualizerSensitivity))
            {
                Sensitivity = _settings.VisualizerSensitivity;
            }
        }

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
                for (int i = 0; i < BarHeights.Count; i++)
                    BarHeights[i] = 0;

                OnPropertyChanged(nameof(BarHeights));
            }
        }

        private void OnAudioPositionChanged(object sender, TimeSpan position)
        {
            if (_audioPlayerService != null)
            {
                IsPlaying = _audioPlayerService.IsPlaying;
            }
        }

        // ==================== CORE LOOP ====================

        private void UpdateBars()
        {
            bool isPlaying = _audioPlayerService?.IsPlaying ?? false;

            if (!isPlaying || _audioPlayerService == null)
            {
                FadeOutBars();
                return;
            }

            var fftData = _audioPlayerService.GetFFTData();

            if (fftData != null && fftData.Length > 0 && HasEnergy(fftData))
            {
                UpdateBarsFromFft(fftData);
            }
            else
            {
                UpdateSyntheticWave();
            }
        }

        private bool HasEnergy(float[] data)
        {
            double sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                double v = data[i];
                sum += v * v;
                if (sum > 1e-7)
                    return true;
            }
            return false;
        }

        private void UpdateBarsFromFft(float[] fftData)
        {
            int fftLength = fftData.Length;
            int halfLength = fftLength / 2;
            double centerIndex = (BarHeights.Count - 1) / 2.0;

            for (int i = 0; i < BarHeights.Count; i++)
            {
                double normalizedPosition = (double)i / (BarHeights.Count - 1);
                double mappedPosition = Math.Pow(normalizedPosition, 1.8);

                int fftIndex = (int)(mappedPosition * (halfLength - 1)) + 1;
                fftIndex = Math.Clamp(fftIndex, 1, halfLength - 1);

                double fftValue = 0;
                int avgRange = 3;
                int avgCount = 0;

                for (int offset = -avgRange; offset <= avgRange; offset++)
                {
                    int sampleIndex = fftIndex + offset;
                    if (sampleIndex >= 1 && sampleIndex < halfLength)
                    {
                        fftValue += Math.Abs(fftData[sampleIndex]);
                        avgCount++;
                    }
                }

                if (avgCount > 0)
                    fftValue /= avgCount;

                double magnitude = fftValue;
                double db = 20 * Math.Log10(magnitude + 1e-7);

                double norm = (db + 60.0) / 60.0;
                norm = Math.Clamp(norm, 0.0, 1.0);

                double sensFactor = 0.5 + (Sensitivity / 100.0) * 1.5;
                norm *= sensFactor;
                norm = Math.Clamp(norm, 0.0, 1.0);

                int targetHeight = (int)(norm * MaxBarHeight);

                // ===== Center weighting: giữa cao, hai bên nhỏ dần =====
                double dist = Math.Abs(i - centerIndex) / centerIndex;   // 0 ở giữa, 1 ở rìa
                double window = 0.3 + 0.7 * (1.0 - dist);                // 1 ở giữa, 0.3 ở rìa
                targetHeight = (int)(targetHeight * window);

                if (targetHeight > 0)
                    targetHeight = Math.Max(10, targetHeight);

                int currentHeight = BarHeights[i];
                int smoothHeight = (int)(currentHeight * 0.7 + targetHeight * 0.3);

                BarHeights[i] = smoothHeight;
            }

            OnPropertyChanged(nameof(BarHeights));
        }

        private void UpdateSyntheticWave()
        {
            _syntheticPhase += 0.25;
            double centerIndex = (BarHeights.Count - 1) / 2.0;

            for (int i = 0; i < BarHeights.Count; i++)
            {
                double t = (double)i / (BarHeights.Count - 1);

                double wave = Math.Sin(_syntheticPhase + t * 3.0 * Math.PI);
                wave *= 0.7 + 0.3 * Math.Sin(_syntheticPhase * 0.5);

                double norm = (wave + 1.0) / 2.0;

                double baseAmplitude = MaxBarHeight;

                int targetHeight = (int)(norm * baseAmplitude);

                // Center weighting giống FFT
                double dist = Math.Abs(i - centerIndex) / centerIndex;
                double window = 0.3 + 0.7 * (1.0 - dist);
                targetHeight = (int)(targetHeight * window);

                int currentHeight = BarHeights[i];
                int smoothHeight = (int)(currentHeight * 0.7 + targetHeight * 0.3);

                BarHeights[i] = smoothHeight;
            }

            OnPropertyChanged(nameof(BarHeights));
        }

        private void FadeOutBars()
        {
            bool changed = false;

            for (int i = 0; i < BarHeights.Count; i++)
            {
                if (BarHeights[i] > 0)
                {
                    BarHeights[i] = Math.Max(0, BarHeights[i] - 10);
                    changed = true;
                }
            }

            if (changed)
                OnPropertyChanged(nameof(BarHeights));
        }
    }
}
