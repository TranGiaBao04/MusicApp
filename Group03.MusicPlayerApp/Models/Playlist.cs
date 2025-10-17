using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Group03.MusicPlayerApp.Models
{
    /// <summary>
    /// Model cho playlist (dùng trong UI binding).
    /// Owner: Thành viên 1 (Team Lead)
    /// </summary>
    public class Playlist : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private string _description;
        private DateTime _createdDate;
        private ObservableCollection<Song> _songs;
        
        // ==================== PROPERTIES ====================
        
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }
        
        public DateTime CreatedDate
        {
            get => _createdDate;
            set => SetProperty(ref _createdDate, value);
        }
        
        /// <summary>
        /// Danh sách bài hát trong playlist.
        /// Dùng ObservableCollection để UI tự động cập nhật khi thêm/xóa bài.
        /// </summary>
        public ObservableCollection<Song> Songs
        {
            get => _songs ??= new ObservableCollection<Song>();
            set => SetProperty(ref _songs, value);
        }
        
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
