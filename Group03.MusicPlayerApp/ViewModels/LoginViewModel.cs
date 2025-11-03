using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Helpers;

namespace Group03.MusicPlayerApp.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly IAuthService _authService;

        private string _username = string.Empty;
        private string _statusMessage = string.Empty;
        private bool _isBusy = false;

        public LoginViewModel(IAuthService authService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        }

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Attempt to login with given password (plain-text). Returns true on success.
        /// </summary>
        public async Task<bool> LoginAsync(string password)
        {
            try
            {
                IsBusy = true;
                StatusMessage = string.Empty;

                var user = await _authService.LoginAsync(Username ?? string.Empty, password ?? string.Empty);
                if (user == null)
                {
                    StatusMessage = "Tên đăng nhập hoặc mật khẩu không đúng.";
                    return false;
                }

                StatusMessage = $"Đăng nhập thành công. Xin chào {user.DisplayName}!";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = "Lỗi khi đăng nhập: " + ex.Message;
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
