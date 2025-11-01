using System.Windows;
using System.Windows.Controls;

namespace Group03.MusicPlayerApp.Helpers
{
    /// <summary>
    /// Helper để animate ScrollViewer.VerticalOffset (property read-only không animate trực tiếp được)
    /// </summary>
    public static class ScrollViewerAnimationHelper
    {
        public static readonly DependencyProperty AnimatedVerticalOffsetProperty =
        DependencyProperty.RegisterAttached(
         "AnimatedVerticalOffset",
     typeof(double),
      typeof(ScrollViewerAnimationHelper),
         new PropertyMetadata(0.0, OnAnimatedVerticalOffsetChanged));

        public static double GetAnimatedVerticalOffset(DependencyObject obj)
        {
            return (double)obj.GetValue(AnimatedVerticalOffsetProperty);
        }

        public static void SetAnimatedVerticalOffset(DependencyObject obj, double value)
        {
            obj.SetValue(AnimatedVerticalOffsetProperty, value);
        }

        private static void OnAnimatedVerticalOffsetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ScrollViewer scrollViewer)
            {
                scrollViewer.ScrollToVerticalOffset((double)e.NewValue);
            }
        }
    }
}
