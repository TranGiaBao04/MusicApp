using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Group03.MusicPlayerApp.Models
{
    /// <summary>
    /// Model cho bài hát (dùng trong UI binding).
    /// Owner: Thành viên 1 (Team Lead)
    /// 
    /// NOTE: Model khác với Entity
    /// - Model: dùng cho UI, có INotifyPropertyChanged
    /// - Entity: dùng cho database, có DataAnnotations
    /// - Dùng EntityModelMapper để chuyển đổi
    /// </summary>
    public class Song : INotifyPropertyChanged
    {
        private int _id;
        private string _title;
        private string _artist;
        private string _album;
        private TimeSpan _duration;
        private string _filePath;
        private string _coverArtPath;
        private int _playCount;
        private DateTime _dateAdded;
        private bool _isFavorite;
        private string? _lyrics;
        private string? _lyricsPath;
        
        // ==================== PROPERTIES ====================
        
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
        
        public string Artist
        {
            get => _artist;
            set => SetProperty(ref _artist, value);
        }
        
        public string Album
        {
            get => _album;
            set => SetProperty(ref _album, value);
        }
        
        public TimeSpan Duration
        {
            get => _duration;
            set => SetProperty(ref _duration, value);
        }
        
        public string FilePath
        {
            get => _filePath;
            set => SetProperty(ref _filePath, value);
        }
        
        public string CoverArtPath
        {
            get => _coverArtPath;
            set => SetProperty(ref _coverArtPath, value);
        }
        
        public int PlayCount
        {
            get => _playCount;
            set => SetProperty(ref _playCount, value);
        }
        
        public DateTime DateAdded
        {
            get => _dateAdded;
            set => SetProperty(ref _dateAdded, value);
        }
        
        /// <summary>
        /// Đánh dấu bài hát có phải là yêu thích hay không.
        /// </summary>
        public bool IsFavorite
        {
            get => _isFavorite;
            set => SetProperty(ref _isFavorite, value);
        }

        /// <summary>
        /// Lyrics in LRC format
        /// </summary>
        public string? Lyrics
        {
            get => _lyrics;
            set => SetProperty(ref _lyrics, value);
        }

        /// <summary>
        /// Path to external .lrc file
        /// </summary>
        public string? LyricsPath
        {
            get => _lyricsPath;
            set => SetProperty(ref _lyricsPath, value);
        }

    /// <summary>
    /// Owner user id (mapped from SongEntity.UserProfileId)
    /// </summary>
    public int UserProfileId { get; set; }

        // ==================== INPC IMPLEMENTATION ====================

        public event PropertyChangedEventHandler PropertyChanged;
        
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(storage, value)) return false;
            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
