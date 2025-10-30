using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Helpers;

namespace Group03.MusicPlayerApp.ViewModels
{
    /// <summary>
    /// ViewModel cho Audio Visualizer v?i FFT animation.
    /// Owner: TV5 (Special Features Engineer)
    /// 
    /// FEATURES:
    /// - Mock animation v?i 64 bars (20Hz - 20kHz range)
    /// - 60 FPS smooth animation
    /// - Customizable speed & colors
    /// - Integration v?i IAudioPlayerService (khi có FFT data)
    /// 
    /// TODO:
    /// - K?t n?i v?i AudioPlayerService.GetFFTData() khi TV2 implement
    /// - Thêm themes (Neon, Rainbow, Classic)
    /// - Save visualization settings
    /// </summary>
    public class VisualizerViewModel : ViewModelBase
    {
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly DispatcherTimer _animationTimer;
        private readonly Random _random = new();
        
        // Animation bars data
        private readonly int BarCount = 64;
        private readonly double[] _barHeights;
        private readonly double[] _targetHeights;
        private readonly double[] _velocities;
        
        // Properties
        private bool _isAnimationEnabled = true;
        private double _animationSpeed = 1.0;
        private string _currentSongTitle = "Mock Song - Test Artist";
        private double _currentFPS = 60.0;
        private bool _isPlaying = false;
        
        public VisualizerViewModel(IAudioPlayerService audioPlayerService)
        {
            _audioPlayerService = audioPlayerService;
            
            // Initialize arrays
            _barHeights = new double[BarCount];
            _targetHeights = new double[BarCount];
            _velocities = new double[BarCount];
            
            // Setup animation timer (60 FPS)
            _animationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(1000.0 / 60)
            };
            _animationTimer.Tick += AnimationTimer_Tick;
            
            // Subscribe to audio events
            if (_audioPlayerService != null)
            {
                _audioPlayerService.PositionChanged += OnPositionChanged;
                _audioPlayerService.PlaybackFinished += OnPlaybackFinished;
            }
            
            // Start with mock animation
            StartMockAnimation();
        }
        
        // ==================== PROPERTIES ====================
        
        public bool IsAnimationEnabled
        {
            get => _isAnimationEnabled;
            set
            {
                if (SetProperty(ref _isAnimationEnabled, value))
                {
                    if (value)
                        _animationTimer.Start();
                    else
                        _animationTimer.Stop();
                }
            }
        }
        
        public double AnimationSpeed
        {
            get => _animationSpeed;
            set => SetProperty(ref _animationSpeed, value);
        }
        
        public string CurrentSongTitle
        {
            get => _currentSongTitle;
            set => SetProperty(ref _currentSongTitle, value);
        }
        
        public double CurrentFPS
        {
            get => _currentFPS;
            set => SetProperty(ref _currentFPS, value);
        }
        
        public bool IsPlaying
        {
            get => _isPlaying;
            set => SetProperty(ref _isPlaying, value);
        }
        
        // ==================== ANIMATION LOGIC ====================
        
        private void StartMockAnimation()
        {
            // Generate initial random heights
            for (int i = 0; i < BarCount; i++)
            {
                _barHeights[i] = _random.NextDouble() * 100;
                _targetHeights[i] = _random.NextDouble() * 100;
                _velocities[i] = 0;
            }
            
            if (IsAnimationEnabled)
                _animationTimer.Start();
        }
        
        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (!IsAnimationEnabled) return;
            
            // Mock FFT data generation
            UpdateMockFFTData();
            
            // Smooth animation v?i spring physics
            for (int i = 0; i < BarCount; i++)
            {
                // Spring equation: F = -k(x - target) - damping * velocity
                var springForce = (_targetHeights[i] - _barHeights[i]) * 0.1 * AnimationSpeed;
                var dampingForce = _velocities[i] * 0.8;
                
                _velocities[i] += springForce - dampingForce;
                _barHeights[i] += _velocities[i];
                
                // Clamp values
                _barHeights[i] = Math.Max(0, Math.Min(100, _barHeights[i]));
            }
            
            // Trigger UI update
            OnVisualizationDataChanged?.Invoke(_barHeights);
            
            // Update FPS (mock)
            CurrentFPS = 60.0 + _random.NextDouble() * 2 - 1; // 59-61 FPS
        }
        
        private void UpdateMockFFTData()
        {
            // Simulate different frequency responses
            var time = DateTime.Now.Millisecond / 1000.0;
            
            for (int i = 0; i < BarCount; i++)
            {
                var frequency = i / (double)BarCount; // 0-1 normalized frequency
                
                // Mock different frequency bands
                double intensity;
                if (frequency < 0.1) // Bass (20-200 Hz)
                {
                    intensity = 60 + 30 * Math.Sin(time * 4 + i * 0.1);
                }
                else if (frequency < 0.3) // Low-mid (200Hz-2kHz)
                {
                    intensity = 40 + 25 * Math.Sin(time * 6 + i * 0.2);
                }
                else if (frequency < 0.7) // Mid (2-10kHz)
                {
                    intensity = 30 + 20 * Math.Sin(time * 8 + i * 0.3);
                }
                else // High (10-20kHz)
                {
                    intensity = 15 + 15 * Math.Sin(time * 12 + i * 0.5);
                }
                
                // Add randomness cho realistic effect
                intensity += _random.NextDouble() * 10 - 5;
                intensity = Math.Max(0, Math.Min(100, intensity));
                
                _targetHeights[i] = intensity;
            }
        }
        
        // ==================== AUDIO EVENTS ====================
        
        private void OnPositionChanged(object sender, TimeSpan position)
        {
            // Update from audio service
            IsPlaying = _audioPlayerService.IsPlaying;
            
            // TODO: Khi TV2 implement GetFFTData(), thay th? mock data ? ?ây
            if (IsPlaying)
            {
                try
                {
                    var fftData = _audioPlayerService.GetFFTData();
                    if (fftData != null && fftData.Length > 0)
                    {
                        // Use real FFT data
                        for (int i = 0; i < Math.Min(BarCount, fftData.Length); i++)
                        {
                            _targetHeights[i] = Math.Max(0, Math.Min(100, fftData[i] * 100)); // Scale 0-1 to 0-100
                        }
                    }
                }
                catch
                {
                    // Fall back to mock data n?u GetFFTData() ch?a implement
                    // Mock data ?ã ???c handle trong UpdateMockFFTData()
                }
            }
        }
        
        private void OnPlaybackFinished(object sender, EventArgs e)
        {
            IsPlaying = false;
            
            // Fade out animation
            for (int i = 0; i < BarCount; i++)
            {
                _targetHeights[i] = 0;
            }
        }
        
        // ==================== EVENTS ====================
        
        /// <summary>
        /// Event ???c fire m?i frame ?? update UI.
        /// View subscribe event này ?? v? bars trên Canvas.
        /// </summary>
        public event Action<double[]> OnVisualizationDataChanged;
    }
}