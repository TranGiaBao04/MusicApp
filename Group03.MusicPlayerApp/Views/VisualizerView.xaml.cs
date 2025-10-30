using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Group03.MusicPlayerApp.ViewModels;

namespace Group03.MusicPlayerApp.Views
{
    /// <summary>
    /// Code-behind cho VisualizerView.
    /// Owner: TV5 (Special Features Engineer)
    /// 
    /// NOTE: Code-behind ch? x? lý UI rendering, business logic ? ViewModel
    /// </summary>
    public partial class VisualizerView : UserControl
    {
        private VisualizerViewModel _viewModel;
        private List<Rectangle> _fftBars;
        private bool _isCanvasReady = false;
        
        public VisualizerView()
        {
            InitializeComponent();
            _fftBars = new List<Rectangle>();
        }
        
        private void VisualizerCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            _isCanvasReady = true;
            CreateFFTBars();
            
            // Subscribe to ViewModel events
            if (DataContext is VisualizerViewModel viewModel)
            {
                _viewModel = viewModel;
                _viewModel.OnVisualizationDataChanged += UpdateFFTBars;
            }
        }
        
        /// <summary>
        /// T?o 64 bars cho FFT visualization.
        /// </summary>
        private void CreateFFTBars()
        {
            if (!_isCanvasReady) return;
            
            const int barCount = 64;
            var canvasWidth = VisualizerCanvas.ActualWidth;
            var canvasHeight = VisualizerCanvas.ActualHeight;
            
            if (canvasWidth <= 0 || canvasHeight <= 0) return;
            
            // Clear existing bars
            foreach (var bar in _fftBars)
            {
                VisualizerCanvas.Children.Remove(bar);
            }
            _fftBars.Clear();
            
            var barWidth = (canvasWidth - (barCount + 1) * 2) / barCount; // 2px spacing
            var centerY = canvasHeight / 2;
            
            for (int i = 0; i < barCount; i++)
            {
                var bar = new Rectangle
                {
                    Width = Math.Max(2, barWidth),
                    Height = 0,
                    Fill = GetBarGradient(i, barCount),
                    Stroke = new SolidColorBrush(Color.FromArgb(80, 255, 255, 255)),
                    StrokeThickness = 0.5
                };
                
                var x = i * (barWidth + 2) + 2;
                Canvas.SetLeft(bar, x);
                Canvas.SetTop(bar, centerY);
                
                VisualizerCanvas.Children.Add(bar);
                _fftBars.Add(bar);
            }
            
            // Update center line
            CenterLine.X2 = canvasWidth;
            CenterLine.Y1 = centerY;
            CenterLine.Y2 = centerY;
        }
        
        /// <summary>
        /// T?o gradient màu cho t?ng bar (bass = ??, mid = xanh lá, treble = xanh d??ng).
        /// </summary>
        private Brush GetBarGradient(int barIndex, int totalBars)
        {
            var frequency = (double)barIndex / totalBars;
            
            Color startColor, endColor;
            
            if (frequency < 0.33) // Bass (??)
            {
                startColor = Color.FromRgb(255, 87, 34);   // Deep Orange
                endColor = Color.FromRgb(255, 193, 7);     // Amber
            }
            else if (frequency < 0.66) // Mid (xanh lá)
            {
                startColor = Color.FromRgb(76, 175, 80);   // Green
                endColor = Color.FromRgb(139, 195, 74);    // Light Green
            }
            else // Treble (xanh d??ng)
            {
                startColor = Color.FromRgb(33, 150, 243);  // Blue
                endColor = Color.FromRgb(0, 188, 212);     // Cyan
            }
            
            return new LinearGradientBrush
            {
                StartPoint = new Point(0, 1),
                EndPoint = new Point(0, 0),
                GradientStops = new GradientStopCollection
                {
                    new GradientStop(startColor, 0.0),
                    new GradientStop(endColor, 1.0)
                }
            };
        }
        
        /// <summary>
        /// C?p nh?t ?? cao c?a các bars theo FFT data.
        /// </summary>
        private void UpdateFFTBars(double[] barHeights)
        {
            if (!_isCanvasReady || _fftBars.Count == 0) return;
            
            var canvasHeight = VisualizerCanvas.ActualHeight;
            var centerY = canvasHeight / 2;
            var maxBarHeight = centerY - 10; // Leave some margin
            
            for (int i = 0; i < Math.Min(_fftBars.Count, barHeights.Length); i++)
            {
                var normalizedHeight = Math.Max(0, Math.Min(1, barHeights[i] / 100.0));
                var barHeight = normalizedHeight * maxBarHeight;
                
                _fftBars[i].Height = barHeight;
                Canvas.SetTop(_fftBars[i], centerY - barHeight);
                
                // Add glow effect for high values
                if (normalizedHeight > 0.8)
                {
                    _fftBars[i].Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Colors.White,
                        BlurRadius = 10,
                        ShadowDepth = 0,
                        Opacity = normalizedHeight - 0.8
                    };
                }
                else
                {
                    _fftBars[i].Effect = null;
                }
            }
        }
        
        /// <summary>
        /// Handle canvas size changes (responsive design).
        /// </summary>
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            
            if (_isCanvasReady && sizeInfo.WidthChanged)
            {
                CreateFFTBars();
            }
        }
    }
}