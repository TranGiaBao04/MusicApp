using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Group03.MusicPlayerApp.ViewModels
{
    /// <summary>
    /// Base class cho tất cả ViewModel.
    /// Cung cấp implementation của INotifyPropertyChanged để hỗ trợ binding trong WPF.
    /// 
    /// VÍ DỤ SỬ DỤNG:
    /// public class PlayerViewModel : ViewModelBase
    /// {
    ///     private string _title;
    ///     public string Title
    ///     {
    ///         get => _title;
    ///         set => SetProperty(ref _title, value);
    ///     }
    /// }
    /// 
    /// Owner: Thành viên 1 (cung cấp cho cả team)
    /// </summary>
    public class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>
        /// Event phát ra khi property thay đổi.
        /// WPF tự động subscribe để cập nhật UI.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        
        /// <summary>
        /// Gọi event PropertyChanged.
        /// Dùng [CallerMemberName] để tự động lấy tên property gọi method này.
        /// </summary>
        /// <param name="propertyName">Tên property (tự động điền nhờ CallerMemberName)</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
        /// <summary>
        /// Helper method để set property và tự động phát PropertyChanged nếu giá trị thay đổi.
        /// </summary>
        /// <typeparam name="T">Kiểu dữ liệu của property</typeparam>
        /// <param name="storage">Reference đến backing field</param>
        /// <param name="value">Giá trị mới</param>
        /// <param name="propertyName">Tên property (tự động điền)</param>
        /// <returns>True nếu giá trị thay đổi, False nếu giống cũ</returns>
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
        {
            // So sánh giá trị cũ và mới
            if (EqualityComparer<T>.Default.Equals(storage, value))
            {
                return false; // Không thay đổi
            }
            
            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
