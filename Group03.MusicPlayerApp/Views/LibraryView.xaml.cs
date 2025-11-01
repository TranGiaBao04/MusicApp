// Trong file: Views/LibraryView.xaml.cs
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.ViewModels;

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
    }
}