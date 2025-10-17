using System;
using System.Windows.Input;

namespace Group03.MusicPlayerApp.Helpers
{
    /// <summary>
    /// Implementation đơn giản của ICommand cho WPF MVVM.
    /// Dùng để bind Button.Command trong XAML với method trong ViewModel.
    /// 
    /// VÍ DỤ SỬ DỤNG:
    /// public ICommand PlayCommand { get; }
    /// 
    /// PlayCommand = new RelayCommand(
    ///     execute: () => _audioService.Play(),
    ///     canExecute: () => _audioService.CurrentSong != null
    /// );
    /// 
    /// Owner: Thành viên 1 (cung cấp cho cả team)
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;
        
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="execute">Action được gọi khi command thực thi</param>
        /// <param name="canExecute">Func kiểm tra xem command có thể thực thi không (optional)</param>
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        
        /// <summary>
        /// Event phát ra khi CanExecute thay đổi.
        /// WPF tự động subscribe để enable/disable button.
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
        
        /// <summary>
        /// Kiểm tra xem command có thể thực thi không.
        /// </summary>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute();
        }
        
        /// <summary>
        /// Thực thi command.
        /// </summary>
        public void Execute(object parameter)
        {
            _execute();
        }
    }
    
    /// <summary>
    /// Generic version của RelayCommand, nhận parameter.
    /// 
    /// VÍ DỤ SỬ DỤNG:
    /// public ICommand SelectSongCommand { get; }
    /// 
    /// SelectSongCommand = new RelayCommand<Song>(
    ///     execute: (song) => PlaySong(song)
    /// );
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool> _canExecute;
        
        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
        
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute((T)parameter);
        }
        
        public void Execute(object parameter)
        {
            _execute((T)parameter);
        }
    }
}
