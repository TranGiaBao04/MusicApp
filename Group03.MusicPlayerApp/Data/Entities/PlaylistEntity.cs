using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Group03.MusicPlayerApp.Data.Entities
{
    /// <summary>
    /// Entity cho playlist trong database.
    /// Map với bảng "Playlists" trong SQL Server.
    /// Owner: Thành viên 6 (Data & Intelligence Engineer)
    /// 
    /// NOTE: Many-to-many relationship giữa Playlist và Song
    /// cần bảng trung gian PlaylistSongEntity (tạo sau nếu cần).
    /// </summary>
    [Table("Playlists")]
    public class PlaylistEntity
    {
        /// <summary>
        /// Primary key tự động tăng.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        /// <summary>
        /// Tên playlist.
        /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Mô tả playlist (optional).
        /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }
        
        /// <summary>
        /// Ngày tạo playlist.
        /// </summary>
        public DateTime CreatedDate { get; set; }
        
            // Owner (one user can own many playlists)
            [Required]
            public int UserProfileId { get; set; }

            [ForeignKey(nameof(UserProfileId))]
            public UserProfileEntity? UserProfile { get; set; }
        
        /// <summary>
        /// Navigation property: danh sách bài hát trong playlist.
        /// EF Core sẽ tự động quản lý many-to-many nếu cấu hình đúng.
        /// </summary>
        public ICollection<SongEntity> Songs { get; set; } = new List<SongEntity>();
    }
}
