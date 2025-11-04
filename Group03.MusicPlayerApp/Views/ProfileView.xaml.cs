using System.Windows.Controls;
using Group03.MusicPlayerApp.ViewModels;

namespace Group03.MusicPlayerApp.Views
{
    public partial class ProfileView : UserControl
    {
        public ProfileView()
        {
            InitializeComponent();

            // Reload data khi view được hiển thị
            this.Loaded += ProfileView_Loaded;
            this.IsVisibleChanged += ProfileView_IsVisibleChanged;
        }

        /// <summary>
        /// Reload khi view được load lần đầu
        /// </summary>
        private async void ProfileView_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            await ReloadDataAsync();
        }

        /// <summary>
        /// Reload khi user chuyển tab về ProfileView
        /// </summary>
        private async void ProfileView_IsVisibleChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
        {
            if (this.IsVisible && e.NewValue is bool isVisible && isVisible)
            {
                await ReloadDataAsync();
            }
        }

        /// <summary>
        /// Helper method để reload data từ ViewModel
        /// </summary>
        private async System.Threading.Tasks.Task ReloadDataAsync()
        {
            if (DataContext is ProfileViewModel viewModel)
            {
                System.Diagnostics.Debug.WriteLine("[ProfileView] Reloading user data...");
                await viewModel.ReloadUserDataAsync();
            }
        }
    }
}
