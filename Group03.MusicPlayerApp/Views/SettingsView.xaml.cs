using System.Windows.Controls;
using Group03.MusicPlayerApp.ViewModels;

namespace Group03.MusicPlayerApp.Views
{
    /// <summary>
    /// Code-behind cho SettingsView.
    /// Ch? x? lý UI logic, business logic n?m trong SettingsViewModel.
    /// Owner: Thành viên 6 (Data & Settings)
    /// </summary>
    public partial class SettingsView : UserControl
    {
        public SettingsView(SettingsViewModel viewModel)
     {
            InitializeComponent();
            DataContext = viewModel;
   }
    }
}
