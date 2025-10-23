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
        public PlayerView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Xử lý khi user bắt đầu kéo slider.
        /// Thông báo cho ViewModel để tắm update từ event PositionChanged.
        /// </summary>
        private void PositionSlider_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is PlayerViewModel viewModel)
            {
                viewModel.OnSliderDragStarted();
            }
        }

        /// <summary>
        /// Xử lý khi user thả slider.
        /// Thông báo cho ViewModel để bật lại update từ event PositionChanged.
        /// </summary>
        private void PositionSlider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is PlayerViewModel viewModel)
            {
                viewModel.OnSliderDragCompleted();
            }
        }

        // TODO: Thêm keyboard shortcuts (Space, Ctrl+Left, Ctrl+Right)
        // protected override void OnKeyDown(KeyEventArgs e) { ... }
    }
}
