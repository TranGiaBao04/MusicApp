using System.Windows;
using Group03.MusicPlayerApp.ViewModels;

namespace Group03.MusicPlayerApp.Views
{
    /// <summary>
    /// Interaction logic for LoginDialog.xaml
    /// </summary>
    public partial class LoginDialog : Window
    {
        public LoginDialog()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(DataContext is LoginViewModel vm)) return;

            var password = PasswordBox.Password;

            // Disable UI while logging in
            LoginButton.IsEnabled = false;
            CancelButton.IsEnabled = false;

            var ok = await vm.LoginAsync(password);

            LoginButton.IsEnabled = true;
            CancelButton.IsEnabled = true;

            if (ok)
            {
                this.DialogResult = true;
                this.Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
