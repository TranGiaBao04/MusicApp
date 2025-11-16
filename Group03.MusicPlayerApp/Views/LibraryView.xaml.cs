// Trong file: Views/LibraryView.xaml.cs
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Group03.MusicPlayerApp.Views
{
    /// <summary>
    /// Interaction logic for LibraryView.xaml
    /// </summary>
    public partial class LibraryView : UserControl
    {
        private LibraryViewModel? _viewModel;

        // Constructor với DI - inject LibraryViewModel từ App.xaml.cs
        public LibraryView(LibraryViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;

            // Subscribe vào event Loaded để load data
            Loaded += LibraryView_Loaded;

            // ✅ Focus vào ScrollViewer khi view được load để nhận mouse wheel events
            Loaded += (s, e) =>
            {
                var scrollViewer = FindName("MainScrollViewer") as ScrollViewer;
                scrollViewer?.Focus();
            };
        }

        // Load data khi View được hiển thị
        private void LibraryView_Loaded(object sender, RoutedEventArgs e)
        {
            // ✅ FIX: Luôn refresh danh sách khi view hiển thị
            // Điều này đảm bảo sau khi import, danh sách được cập nhật
            if (_viewModel != null)
            {
                System.Diagnostics.Debug.WriteLine($"[LibraryView] Loaded event - Current AllSongs count: {_viewModel.AllSongs.Count}");
                System.Diagnostics.Debug.WriteLine($"[LibraryView] Loaded event - Current FilteredSongs count: {_viewModel.FilteredSongs.Count}");

                // Gọi command LoadAllSongsCommand để refresh
                if (_viewModel.LoadAllSongsCommand.CanExecute(null))
                {
                    // Execute sẽ tự động chạy async nếu command là AsyncRelayCommand
                    _viewModel.LoadAllSongsCommand.Execute(null);

                    System.Diagnostics.Debug.WriteLine($"[LibraryView] After load - AllSongs count: {_viewModel.AllSongs.Count}");
                    System.Diagnostics.Debug.WriteLine($"[LibraryView] After load - FilteredSongs count: {_viewModel.FilteredSongs.Count}");
                }
            }
        }
        private void SongsScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var scrollViewer = (ScrollViewer)sender;

            double scrollSpeed = 3; // tăng số này lên = cuộn nhanh hơn (mặc định ~1)

            if (e.Delta > 0)
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - scrollSpeed * 20);
            else
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + scrollSpeed * 20);

            e.Handled = true;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel == null)
                return;

            // Lấy danh sách bài hát đã import (AllSongs)
            var source = _viewModel.AllSongs;

            if (source == null || source.Count == 0)
            {
                _viewModel.StatusMessage = "Không có bài hát nào được import.";
                MessageBox.Show("Không có bài hát nào trong thư viện. Vui lòng import trước.", "Ngẫu nhiên 5 bài", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Chọn ngẫu nhiên tối đa 5 bài (dùng Random.Shared trên .NET 9)
            var rnd = Random.Shared;
            var randomFive = source.OrderBy(_ => rnd.Next()).Take(5).ToList();

            // Hiển thị kết quả cho người dùng
            var sb = new StringBuilder();
            for (int i = 0; i < randomFive.Count; i++)
            {
                var s = randomFive[i];
                sb.AppendLine($"{i + 1}. {s.Title} — {s.Artist}");
            }

            MessageBox.Show(sb.ToString(), "5 bài hát ngẫu nhiên", MessageBoxButton.OK, MessageBoxImage.Information);
            _viewModel.StatusMessage = $"Hiển thị {randomFive.Count} bài hát ngẫu nhiên từ thư viện.";
        }
    }
}