using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Helpers;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace Group03.MusicPlayerApp.Views
{
    public partial class NowPlayingView : UserControl
    {
        public event EventHandler? CloseRequested;

        private readonly ObservableCollection<LyricLine> _lyricLines = new();
        private readonly DispatcherTimer _lyricsTimer = new();
        private Storyboard? _discSpinStoryboard;
        private PlayerViewModel? _playerVm;
        private int _currentIndex = -1;
        private bool _isLyricsVisible = false;
        private bool _isScrollMode = true;
        private bool _isInitialized = false;
        private bool _isHovering = false;
        private double _baseScale = 1.0;
        private double _targetGlowBlur = 20;
        private double _targetGlowOpacity = 0.45;
        private static readonly Regex LrcTimestampRegex = new(@"\[(\d{2}):(\d{2})(?:\.(\d{1,3}))?\]", RegexOptions.Compiled);

        public NowPlayingView()
        {
            InitializeComponent();
            LyricsItemsControl.ItemsSource = _lyricLines;
        }

        public void Initialize(PlayerViewModel vm)
        {
            if (vm == null) throw new ArgumentNullException(nameof(vm));

            _playerVm = vm;

            if (_isInitialized) return;

            _lyricsTimer.Interval = TimeSpan.FromMilliseconds(80);
            _lyricsTimer.Tick += LyricsTimer_Tick;
            _currentIndex = -1;
            _discSpinStoryboard = (Storyboard?)Resources["DiscSpinStoryboard"];
            vm.PropertyChanged += PlayerViewModel_PropertyChanged;
            UpdateDiscAnimation(vm.IsPlaying);
            _isInitialized = true;
        }

        private void UpdateDiscAnimation(bool isPlaying)
        {
            if (isPlaying)
            {
                DiscRotateTransform.BeginAnimation(RotateTransform.AngleProperty, null);
                _discSpinStoryboard?.Begin(this, true);
                _baseScale = 1.03;
                AnimateScale();
                ApplyGlowTarget(25, 0.55);
            }
            else
            {
                _discSpinStoryboard?.Stop(this);
                SlowStopSpin();
                _baseScale = 0.96;
                AnimateScale();
                ApplyGlowTarget(18, 0.4);
            }
        }

        private void AnimateScale()
        {
            var target = _isHovering ? _baseScale + 0.03 : _baseScale;
            var animation = new DoubleAnimation(target, TimeSpan.FromMilliseconds(260))
            {
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseOut }
            };
            DiscScaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, animation);
            DiscScaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, animation);
        }

        private void ApplyGlowTarget(double blur, double opacity)
        {
            _targetGlowBlur = blur;
            _targetGlowOpacity = opacity;
            AnimateGlow(blur, opacity);
        }

        private void AnimateGlow(double blur, double opacity)
        {
            if (DiscGlowEffect == null) return;

            var blurAnimation = new DoubleAnimation(blur, TimeSpan.FromMilliseconds(260))
            {
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseOut }
            };
            DiscGlowEffect.BeginAnimation(DropShadowEffect.BlurRadiusProperty, blurAnimation);

            var opacityAnimation = new DoubleAnimation(opacity, TimeSpan.FromMilliseconds(260))
            {
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseOut }
            };
            DiscGlowEffect.BeginAnimation(DropShadowEffect.OpacityProperty, opacityAnimation);
        }

        private void SlowStopSpin()
        {
            var currentAngle = DiscRotateTransform.Angle % 360;
            var stopAnimation = new DoubleAnimation
            {
                From = currentAngle,
                To = currentAngle + 22,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new CircleEase { EasingMode = EasingMode.EaseOut },
                FillBehavior = FillBehavior.Stop
            };
            stopAnimation.Completed += (s, e) => DiscRotateTransform.Angle = (currentAngle + 22) % 360;
            DiscRotateTransform.BeginAnimation(RotateTransform.AngleProperty, stopAnimation);
        }

        private void PlayerViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(PlayerViewModel.IsPlaying) && _playerVm != null)
            {
                Dispatcher.Invoke(() => UpdateDiscAnimation(_playerVm.IsPlaying));
            }
        }

        public void LoadLyrics(string? lyricsText)
        {
            // Ensure we operate on UI thread because _lyricLines is bound to UI
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.Invoke(() => LoadLyrics(lyricsText));
                return;
            }

            try
            {
                // Stop timer to avoid ticks while we modify the collection
                _lyricsTimer.Stop();

                _currentIndex = -1;

                // Clear collection safely on UI thread
                _lyricLines.Clear();
                ResetActiveLineState();

                if (string.IsNullOrWhiteSpace(lyricsText))
                {
                    AddPlaceholderLine();
                }
                else
                {
                    var parsed = ParseLrc(lyricsText);
                    if (parsed.Count == 0)
                    {
                        AddPlaceholderLine();
                    }
                    else
                    {
                        foreach (var line in parsed)
                        {
                            _lyricLines.Add(line);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Swallow any exception to avoid crashing the app; log for debugging
                System.Diagnostics.Debug.WriteLine($"[NowPlayingView] LoadLyrics error: {ex}");
                // Fallback to placeholder
                try
                {
                    _lyricLines.Clear();
                    AddPlaceholderLine();
                }
                catch { }
            }
            finally
            {
                // If lyrics panel visible, start syncing
                if (_isLyricsVisible && _isInitialized && _playerVm != null && _lyricLines.Count > 0)
                {
                    _currentIndex = -1;
                    _lyricsTimer.Stop();
                    _lyricsTimer.Start();
                }
            }
        }

        private static List<LyricLine> ParseLrc(string lyricsText)
        {
            var parsed = new List<LyricLine>();
            var lines = lyricsText
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line));

            foreach (var rawLine in lines)
            {
                var matches = LrcTimestampRegex.Matches(rawLine);
                if (matches.Count == 0)
                    continue;

                var lyricText = LrcTimestampRegex.Replace(rawLine, string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(lyricText))
                    continue;

                foreach (Match match in matches)
                {
                    if (!int.TryParse(match.Groups[1].Value, out var minutes))
                        continue;

                    if (!int.TryParse(match.Groups[2].Value, out var seconds))
                        continue;

                    var milliseconds = 0;
                    if (match.Groups.Count > 3 && match.Groups[3].Success)
                    {
                        var rawMilliseconds = match.Groups[3].Value;
                        var normalized = rawMilliseconds.Length >= 3
                            ? rawMilliseconds.Substring(0, 3)
                            : rawMilliseconds.PadRight(3, '0');

                        if (int.TryParse(normalized, out var ms))
                        {
                            milliseconds = ms;
                        }
                    }

                    var time = TimeSpan.FromMinutes(minutes)
                             + TimeSpan.FromSeconds(seconds)
                             + TimeSpan.FromMilliseconds(milliseconds);

                    parsed.Add(new LyricLine
                    {
                        Time = time,
                        Text = lyricText,
                        IsActive = false
                    });
                }
            }

            return parsed.OrderBy(line => line.Time).ToList();
        }

        private void AddPlaceholderLine()
        {
            _lyricLines.Add(new LyricLine
            {
                Time = TimeSpan.Zero,
                Text = "No lyrics available for this song",
                IsActive = true
            });
        }

        public void StartLyricsSync()
        {
            if (!_isInitialized || _playerVm == null || _lyricLines.Count == 0)
                return;

            ResetActiveLineState();
            _currentIndex = -1;
            _lyricsTimer.Stop();
            _lyricsTimer.Start();
        }

        public void StopLyricsSync()
        {
            _lyricsTimer.Stop();
        }

        private void ResetActiveLineState()
        {
            foreach (var line in _lyricLines)
            {
                line.IsActive = false;
            }
        }

        private void LyricsTimer_Tick(object? sender, EventArgs e)
        {
            try
            {
                if (_playerVm == null || _lyricLines.Count == 0)
                    return;

                var currentTime = _playerVm.CurrentPosition;
                var newIndex = -1;

                // Walk backwards to find last line <= currentTime
                for (int i = _lyricLines.Count - 1; i >= 0; i--)
                {
                    if (_lyricLines[i].Time <= currentTime)
                    {
                        newIndex = i;
                        break;
                    }
                }

                if (newIndex == _currentIndex)
                    return;

                if (_currentIndex >= 0 && _currentIndex < _lyricLines.Count)
                {
                    _lyricLines[_currentIndex].IsActive = false;
                }

                _currentIndex = newIndex;

                if (newIndex >= 0 && newIndex < _lyricLines.Count)
                {
                    _lyricLines[newIndex].IsActive = true;

                    if (_isScrollMode)
                    {
                        ScrollToLyricLine(_lyricLines[newIndex]);
                    }
                }
            }
            catch (Exception ex)
            {
                // Prevent exceptions from bubbling up and crashing app
                System.Diagnostics.Debug.WriteLine($"[NowPlayingView] LyricsTimer_Tick error: {ex}");
            }
        }

        private void ScrollToLyricLine(LyricLine line)
        {
            var index = _lyricLines.IndexOf(line);
            if (index < 0)
                return;

            var container = LyricsItemsControl.ItemContainerGenerator.ContainerFromIndex(index) as FrameworkElement;
            if (container == null)
                return;

            var offset = container.TransformToAncestor(LyricsScrollViewer).Transform(new Point(0, 0)).Y;
            var viewportHeight = LyricsScrollViewer.ViewportHeight;
            var targetOffset = LyricsScrollViewer.VerticalOffset + offset - (viewportHeight / 2);

            var animation = new DoubleAnimation
            {
                From = LyricsScrollViewer.VerticalOffset,
                To = Math.Max(0, targetOffset),
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            var storyboard = new Storyboard();
            Storyboard.SetTarget(animation, LyricsScrollViewer);
            Storyboard.SetTargetProperty(animation, new PropertyPath(ScrollViewerAnimationHelper.AnimatedVerticalOffsetProperty));
            storyboard.Children.Add(animation);
            storyboard.Begin();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
            StopLyricsSync();
        }

        private void LyricsButton_Click(object sender, RoutedEventArgs e)
        {
            _isLyricsVisible = !_isLyricsVisible;

            if (_isLyricsVisible)
            {
                LyricsPanel.Visibility = Visibility.Visible;

                var fadeIn = new DoubleAnimation
                {
                    From = 0,
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(300)
                };
                LyricsPanel.BeginAnimation(OpacityProperty, fadeIn);

                StartLyricsSync();
            }
            else
            {
                var fadeOut = new DoubleAnimation
                {
                    From = 1,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300)
                };
                fadeOut.Completed += (s, args) => LyricsPanel.Visibility = Visibility.Collapsed;
                LyricsPanel.BeginAnimation(OpacityProperty, fadeOut);

                StopLyricsSync();
            }
        }

        private void ToggleLyricsMode_Click(object sender, RoutedEventArgs e)
        {
            _isScrollMode = !_isScrollMode;

            LyricsModeIcon.Kind = _isScrollMode
                ? MaterialDesignThemes.Wpf.PackIconKind.FormatTextVariant
                : MaterialDesignThemes.Wpf.PackIconKind.FormatText;

            ((Button)sender).ToolTip = _isScrollMode
                ? "Scroll Mode (Auto-scroll)"
                : "Highlight Mode (Static)";
        }

        private void DiscContainer_MouseEnter(object sender, MouseEventArgs e)
        {
            _isHovering = true;
            AnimateScale();
            AnimateGlow(_targetGlowBlur + 4, Math.Min(0.85, _targetGlowOpacity + 0.15));
        }

        private void DiscContainer_MouseLeave(object sender, MouseEventArgs e)
        {
            _isHovering = false;
            AnimateScale();
            AnimateGlow(_targetGlowBlur, _targetGlowOpacity);
        }

        private void PositionSlider_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is PlayerViewModel vm)
            {
                vm.OnSliderDragStarted();
            }
        }

        private void PositionSlider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is PlayerViewModel vm)
            {
                vm.OnSliderDragCompleted();
            }
        }
    }
}
