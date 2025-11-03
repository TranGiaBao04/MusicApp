using System;
using System.Collections.Generic;

namespace Group03.MusicPlayerApp.Data.Entities
{
    /// <summary>
    /// Entity cho thông tin profile người dùng.
    /// Chỉ có 1 record duy nhất (Id = 1) cho single-user app.
    /// </summary>
    public class UserProfileEntity
    {
    public int Id { get; set; }

        // Authentication (simple/plain per request: no hashing, no registration handled here)
        // NOTE: Storing plaintext passwords is insecure. This follows the user's explicit request.
        public string Username { get; set; } = "user";
        public string Password { get; set; } = string.Empty;

        // Profile Information
        public string DisplayName { get; set; } = "User";
        public string Email { get; set; } = "";
        public string AvatarPath { get; set; } = ""; // Đường dẫn ảnh đại diện
        public string Bio { get; set; } = "Music lover 🎵";

        // Runtime / login state (persisted for simplicity)
        public bool IsLoggedIn { get; set; } = false;
        public DateTime? LastLogin { get; set; }

        // Statistics (calculated, can be updated by services)
        public int TotalSongs { get; set; } = 0;
        public int TotalPlaylists { get; set; } = 0;
        public int TotalListeningHours { get; set; } = 0;

        // Navigation properties: one user can own many playlists and many songs
        public ICollection<PlaylistEntity> Playlists { get; set; } = new List<PlaylistEntity>();
        public ICollection<SongEntity> Songs { get; set; } = new List<SongEntity>();

        // Timestamps
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
