using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Group03.MusicPlayerApp.Converters
{
    /// <summary>
    /// Chuyển BarHeights (ObservableCollection&lt;int&gt;) + width/height
    /// thành PointCollection để vẽ Polyline dạng sóng.
    /// </summary>
    public class WavePointsConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // Validate basic
            if (values == null || values.Length < 3)
                return new PointCollection();

            if (values[0] is not IEnumerable source ||
                values[1] is not double width ||
                values[2] is not double height ||
                width <= 0 || height <= 0)
            {
                return new PointCollection();
            }

            // Cast về int list (vì BarHeights = ObservableCollection<int>)
            var samples = source.Cast<object>()
                                .Select(x =>
                                {
                                    if (x is int i) return i;
                                    if (x is double d) return (int)d;
                                    return 0;
                                })
                                .ToList();

            if (samples.Count == 0)
                return new PointCollection();

            var points = new PointCollection();

            // Tâm Y ở giữa control
            double centerY = height / 2.0;
            // Biên độ tối đa chiếm 40% chiều cao
            double maxAmplitude = height * 0.4;

            int maxSample = samples.Max();
            if (maxSample <= 0)
                maxSample = 1; // tránh chia 0

            // Khoảng cách giữa các điểm theo chiều X
            double dx = width / Math.Max(1, samples.Count - 1);

            for (int i = 0; i < samples.Count; i++)
            {
                double x = i * dx;

                // Chuẩn hoá biên độ 0..1
                double normalized = samples[i] / (double)maxSample;

                // Biên độ thực tế trên màn hình
                double amplitude = normalized * maxAmplitude;

                // Sóng dao động quanh center line, đi lên (âm) từ center
                double y = centerY - amplitude;

                points.Add(new Point(x, y));
            }

            return points;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
