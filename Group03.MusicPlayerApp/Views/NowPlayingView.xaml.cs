using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Group03.MusicPlayerApp.Views
{
    public partial class NowPlayingView : UserControl
    {
        public event EventHandler? CloseRequested;

        private readonly ObservableCollection<LyricLine> _lyricLines = new();
        private readonly DispatcherTimer _lyricsTimer = new();
        private PlayerViewModel? _playerVm;
        private int _currentIndex = -1;
        private bool _isLyricsVisible = false;
        private bool _isScrollMode = true;
        private bool _isInitialized = false;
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
            _isInitialized = true;
        }

        public void LoadLyrics(string? lyricsText)
        {
            _currentIndex = -1;
            _lyricLines.Clear();

            if (string.IsNullOrWhiteSpace(lyricsText))
            {
                AddPlaceholderLine();
                return;
            }

            var parsed = ParseLrc(lyricsText);
            if (parsed.Count == 0)
            {
                AddPlaceholderLine();
                return;
            }

            foreach (var line in parsed)
            {
                _lyricLines.Add(line);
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
            if (_playerVm == null || _lyricLines.Count == 0)
                return;

            var currentTime = _playerVm.CurrentPosition;
            var newIndex = -1;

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

            if (newIndex >= 0)
            {
                _lyricLines[newIndex].IsActive = true;

                if (_isScrollMode)
                {
                    ScrollToLyricLine(_lyricLines[newIndex]);
                }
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
