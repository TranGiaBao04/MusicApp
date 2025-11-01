using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Group03.MusicPlayerApp.ViewModels;

namespace Group03.MusicPlayerApp.Views
{
    /// <summary>
    /// Code-behind cho PlayerView.
    /// Chỉ xử lý UI logic, business logic nằm trong PlayerViewModel.
    /// Owner: TV3 (PlayerView Engineer)
    /// </summary>
    public partial class PlayerView : UserControl
    {
        private PlayerViewModel? _viewModel;

        // Constructor với DI - App.xaml.cs sẽ inject ViewModel
        public PlayerView(PlayerViewModel viewModel)
        {
            InitializeComponent();

            // ✅ DEBUG LOG
            System.Diagnostics.Debug.WriteLine($"[PlayerView] Constructor called - viewModel is null? {viewModel == null}");

            // Set DataContext để binding hoạt động
            _viewModel = viewModel;
            DataContext = _viewModel;

            // ✅ DEBUG LOG
            System.Diagnostics.Debug.WriteLine($"[PlayerView] DataContext set - DataContext is null? {DataContext == null}");
            System.Diagnostics.Debug.WriteLine($"[PlayerView] DataContext type: {DataContext?.GetType().Name}");

            // ✅ FORCE NOTIFY: Đảm bảo binding được refresh
            Loaded += (s, e) =>
                {
                    System.Diagnostics.Debug.WriteLine($"[PlayerView] Loaded event - DataContext still there? {DataContext != null}");
                    if (DataContext == null && _viewModel != null)
                    {
                        System.Diagnostics.Debug.WriteLine("[PlayerView] WARNING: DataContext was lost! Re-setting...");
                        DataContext = _viewModel;
                    }
                };
        }

        /// <summary>
        /// Xử lý khi user bắt đầu kéo slider.
        /// Thông báo cho ViewModel để tắm update từ event PositionChanged.
        /// </summary>
        // Event handler cho Slider - khi user BẮT ĐẦU kéo
        private void PositionSlider_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Thông báo ViewModel: user đang kéo slider
            // Ngăn không cho audio service update slider (tránh giật)
            _viewModel?.OnSliderDragStarted();
        }

        /// <summary>
        /// Xử lý khi user thả slider.
        /// Thông báo cho ViewModel để bật lại update từ event PositionChanged.
        /// </summary>
        // Event handler cho Slider - khi user THÔI kéo
        private void PositionSlider_PreviewMouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Thông báo ViewModel: user đã thả slider
            // Cho phép audio service update lại slider
            _viewModel?.OnSliderDragCompleted();
        }

        // TODO: Thêm keyboard shortcuts (Space, Ctrl+Left, Ctrl+Right)
        // protected override void OnKeyDown(KeyEventArgs e) { ... }

        private void SongInfo_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Tìm MainWindow parent và gọi ShowNowPlayingView
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowNowPlayingView();
        }
    }
}
