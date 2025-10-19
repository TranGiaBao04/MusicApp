// Trong file: Helpers/AsyncRelayCommand.cs
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Group03.MusicPlayerApp.Helpers
{
    public class AsyncRelayCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool> _canExecute;
        private bool _isExecuting;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public AsyncRelayCommand(Func<Task> execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return !_isExecuting && (_canExecute == null || _canExecute());
        }

        // Hàm này được ICommand yêu cầu
        public async void Execute(object parameter)
        {
            // Sửa lại: Gọi hàm ExecuteAsync(null) vì hàm async không cần parameter
            await ExecuteAsync(null);
        }

        // **** ĐÂY LÀ HÀM BỊ THIẾU MÀ MAINWINDOW TÌM KIẾM ****
        // Hàm này để MainWindow.xaml.cs có thể "await"
        public async Task ExecuteAsync(object parameter)
        {
            if (CanExecute(parameter))
            {
                try
                {
                    _isExecuting = true;
                    CommandManager.InvalidateRequerySuggested();
                    await _execute(); // Chạy hàm async
                }
                finally
                {
                    _isExecuting = false;
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }
    }
}