using System;

namespace Group03.MusicPlayerApp.Data.Entities
{
    /// <summary>
    /// Entity cho thông tin profile người dùng.
    /// Chỉ có 1 record duy nhất (Id = 1) cho single-user app.
    /// </summary>
    public class UserProfileEntity
    {
        public int Id { get; set; } = 1;
        
        // Profile Information
        public string DisplayName { get; set; } = "User";
        public string Email { get; set; } = "";
        public string AvatarPath { get; set; } = ""; // Đường dẫn ảnh đại diện
        public string Bio { get; set; } = "Music lover 🎵";
        
        // Statistics (calculated, not editable)
        public int TotalSongs { get; set; } = 0;
        public int TotalPlaylists { get; set; } = 0;
        public int TotalListeningHours { get; set; } = 0;
    
        // Timestamps
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
