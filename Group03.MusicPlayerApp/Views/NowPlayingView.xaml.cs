using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Helpers;

namespace Group03.MusicPlayerApp.Views
{
    public partial class NowPlayingView : UserControl
    {
        public event EventHandler? CloseRequested;

        private ObservableCollection<LyricLine> _lyrics = new ObservableCollection<LyricLine>();
        private DispatcherTimer? _lyricsTimer;
        private bool _isLyricsVisible = false;
        private bool _isScrollMode = true; // true = scroll, false = highlight only

        public NowPlayingView()
        {
            InitializeComponent();
            InitializeLyrics();
        }

        /// <summary>
        /// Khởi tạo lyrics system
        /// </summary>
        private void InitializeLyrics()
        {
            LyricsItemsControl.ItemsSource = _lyrics;

            // Timer để update active line theo thời gian
            _lyricsTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100) // Check every 100ms
            };
            _lyricsTimer.Tick += LyricsTimer_Tick;
        }

        /// <summary>
        /// Load lyrics cho bài hát hiện tại
        /// Format: [00:12.50]Dòng lời bài hát
        /// </summary>
        public void LoadLyrics(string lyricsText)
        {
            _lyrics.Clear();

            if (string.IsNullOrWhiteSpace(lyricsText))
            {
                // Nếu không có lyrics, hiển thị placeholder
                _lyrics.Add(new LyricLine
                {
                    TimeInSeconds = 0,
                    Text = "No lyrics available for this song",
                    IsActive = true
                });
                return;
            }

            // Parse LRC format
            var lines = lyricsText.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var parsed = ParseLrcLine(line);
                if (parsed != null)
                {
                    _lyrics.Add(parsed);
                }
            }

            // Sort theo timestamp
            var sortedLyrics = _lyrics.OrderBy(l => l.TimeInSeconds).ToList();
            _lyrics.Clear();
            foreach (var lyric in sortedLyrics)
            {
                _lyrics.Add(lyric);
            }
        }

        /// <summary>
        /// Parse LRC format: [mm:ss.xx]Text
        /// </summary>
        private LyricLine? ParseLrcLine(string line)
        {
            try
            {
                // Extract timestamp [mm:ss.xx]
                var timestampEnd = line.IndexOf(']');
                if (timestampEnd < 0) return null;

                var timestamp = line.Substring(1, timestampEnd - 1);
                var text = line.Substring(timestampEnd + 1).Trim();

                if (string.IsNullOrWhiteSpace(text)) return null;

                // Parse mm:ss.xx
                var parts = timestamp.Split(':');
                if (parts.Length != 2) return null;

                var minutes = int.Parse(parts[0]);
                var secondsParts = parts[1].Split('.');
                var seconds = int.Parse(secondsParts[0]);

                // ✅ FIX: Parse centiseconds đúng cách
                double centiseconds = 0;
                if (secondsParts.Length > 1)
                {
                    var cs = secondsParts[1];
                    // Pad to 2 digits: "5" → "50", "500" → "50"
                    if (cs.Length == 1) cs = cs + "0";
                    if (cs.Length > 2) cs = cs.Substring(0, 2);
                    centiseconds = int.Parse(cs) / 100.0;
                }

                var totalSeconds = minutes * 60 + seconds + centiseconds;

                // ✅ LOG để debug
                System.Diagnostics.Debug.WriteLine($"[LRC] Parsed: {timestamp} → {totalSeconds:0.00}s | Text: {text}");

                return new LyricLine
                {
                    TimeInSeconds = totalSeconds,
                    Text = text,
                    IsActive = false
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LRC] Parse error: {line} → {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Update active line dựa trên current position
        /// </summary>
        private void LyricsTimer_Tick(object? sender, EventArgs e)
        {
            if (DataContext is not PlayerViewModel vm) return;

            var currentSeconds = vm.CurrentPosition.TotalSeconds;

            // Tìm dòng active hiện tại
            LyricLine? activeLine = null;
            for (int i = _lyrics.Count - 1; i >= 0; i--)
            {
                if (_lyrics[i].TimeInSeconds <= currentSeconds)
                {
                    activeLine = _lyrics[i];
                    break;
                }
            }

            // ✅ LOG để debug sync
            if (activeLine != null)
            {
                var timeDiff = currentSeconds - activeLine.TimeInSeconds;
                System.Diagnostics.Debug.WriteLine($"[LYRICS] Current: {currentSeconds:0.00}s | Active: {activeLine.TimeInSeconds:0.00}s | Diff: {timeDiff:0.00}s | Text: {activeLine.Text.Substring(0, Math.Min(30, activeLine.Text.Length))}");
            }

            // Update IsActive cho tất cả lines
            foreach (var line in _lyrics)
            {
                line.IsActive = (line == activeLine);
            }

            // Scroll mode: tự động scroll đến dòng active
            if (_isScrollMode && activeLine != null)
            {
                ScrollToLyricLine(activeLine);
            }
        }

        /// <summary>
        /// Scroll đến dòng lyrics cụ thể (smooth animation)
        /// </summary>
        private void ScrollToLyricLine(LyricLine line)
        {
            var index = _lyrics.IndexOf(line);
            if (index < 0) return;

            // Tính offset để dòng active ở giữa viewport
            var container = LyricsItemsControl.ItemContainerGenerator.ContainerFromIndex(index) as FrameworkElement;
            if (container == null) return;

            var offset = container.TransformToAncestor(LyricsScrollViewer).Transform(new Point(0, 0)).Y;
            var viewportHeight = LyricsScrollViewer.ViewportHeight;
            var targetOffset = LyricsScrollViewer.VerticalOffset + offset - (viewportHeight / 2);

            // Smooth scroll animation dùng attached property
            var animation = new DoubleAnimation
            {
                From = LyricsScrollViewer.VerticalOffset,
                To = Math.Max(0, targetOffset),
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            var storyboard = new Storyboard();
            Storyboard.SetTarget(animation, LyricsScrollViewer);
            Storyboard.SetTargetProperty(animation, new PropertyPath(ScrollViewerAnimationHelper.AnimatedVerticalOffsetProperty));
            storyboard.Children.Add(animation);
            storyboard.Begin();
        }

        /// <summary>
        /// Bind waveform data từ VisualizerViewModel
        /// </summary>
        public void SetVisualizerViewModel(VisualizerViewModel visualizerViewModel)
        {
            if (visualizerViewModel != null)
            {
                LeftWaveform.ItemsSource = visualizerViewModel.BarHeights;
                RightWaveform.ItemsSource = visualizerViewModel.BarHeights;
            }
        }

        /// <summary>
        /// Start lyrics sync khi bài hát bắt đầu
        /// </summary>
        public void StartLyricsSync()
        {
            _lyricsTimer?.Start();
        }

        /// <summary>
        /// Stop lyrics sync
        /// </summary>
        public void StopLyricsSync()
        {
            _lyricsTimer?.Stop();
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
                // Show lyrics với fade-in animation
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
                // Hide lyrics với fade-out animation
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

            // Update icon
            LyricsModeIcon.Kind = _isScrollMode
                ? MaterialDesignThemes.Wpf.PackIconKind.FormatTextVariant
                : MaterialDesignThemes.Wpf.PackIconKind.FormatText;

            // Update tooltip
            ((Button)sender).ToolTip = _isScrollMode
                ? "Scroll Mode (Auto-scroll)"
                : "Highlight Mode (Static)";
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