using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Group03.MusicPlayerApp.Models
{
    /// <summary>
    /// Đại diện cho 1 dòng lời bài hát với timestamp
    /// </summary>
    public class LyricLine : INotifyPropertyChanged
    {
        private bool _isActive;

        /// <summary>
        /// Thời điểm dòng này xuất hiện (TimeSpan)
        /// </summary>
        public TimeSpan Time { get; set; }

        /// <summary>
        /// Nội dung lời bài hát
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Dòng này có đang active (đang hát) không?
        /// </summary>
        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
