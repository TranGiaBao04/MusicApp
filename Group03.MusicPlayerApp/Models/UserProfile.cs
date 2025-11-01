using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Group03.MusicPlayerApp.Models
{
    /// <summary>
    /// Model cho User Profile - bind vào UI.
    /// </summary>
    public class UserProfile : INotifyPropertyChanged
    {
        private string _displayName;
        private string _email;
        private string _avatarPath;
        private string _bio;

        public int Id { get; set; } = 1;

        public string DisplayName
        {
            get => _displayName;
            set
            {
                if (_displayName != value)
                {
                    _displayName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                }
            }
        }

        public string AvatarPath
        {
            get => _avatarPath;
            set
            {
                if (_avatarPath != value)
                {
                    _avatarPath = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Bio
        {
            get => _bio;
            set
            {
                if (_bio != value)
                {
                    _bio = value;
                    OnPropertyChanged();
                }
            }
        }

        // Statistics (read-only)
        public int TotalSongs { get; set; }
        public int TotalPlaylists { get; set; }
        public int TotalListeningHours { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime LastUpdated { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
