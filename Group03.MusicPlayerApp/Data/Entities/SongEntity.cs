using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Group03.MusicPlayerApp.Data.Entities
{
    /// <summary>
    /// Entity cho bài hát trong database.
    /// Map với bảng "Songs" trong SQL Server.
    /// Owner: Thành viên 6 (Data & Intelligence Engineer)
    /// 
    /// NOTE: Entity khác với Model/Song.cs
    /// - Entity: dùng cho database (có DataAnnotations, không có INotifyPropertyChanged)
    /// - Model: dùng cho UI binding (có INotifyPropertyChanged, không có DataAnnotations)
    /// - Dùng EntityModelMapper để chuyển đổi qua lại
    /// </summary>
    [Table("Songs")]
    public class SongEntity
    {
        /// <summary>
        /// Primary key tự động tăng.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// Tên bài hát (đọc từ metadata MP3).
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Tên nghệ sĩ.
        /// </summary>
        [MaxLength(500)]
        public string Artist { get; set; } = string.Empty;

        /// <summary>
        /// Tên album.
        /// </summary>
        [MaxLength(500)]
        public string Album { get; set; } = string.Empty;

        /// <summary>
        /// Đường dẫn tuyệt đối đến file nhạc.
        /// </summary>
        [Required]
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Thời lượng bài hát tính bằng Ticks (1 tick = 100 nanoseconds).
        /// Lưu ý: Dù SQL Server hỗ trợ TimeSpan, dự án này lưu bằng ticks (long) để đơn giản
        /// và tương thích đa provider. Khi map sang Model: TimeSpan.FromTicks(DurationTicks)
        /// </summary>
        public long DurationTicks { get; set; }

        /// <summary>
        /// Đường dẫn đến ảnh bìa (optional).
        /// </summary>
        public string CoverArtPath { get; set; } = string.Empty;

        /// <summary>
        /// Số lần bài hát được phát.
        /// </summary>
        public int PlayCount { get; set; }

        /// <summary>
        /// Ngày thêm vào thư viện.
        /// </summary>
        public DateTime DateAdded { get; set; }

            // Owner (one user can own many songs - e.g., imported by a user)
            [Required]
            public int UserProfileId { get; set; }

            [ForeignKey(nameof(UserProfileId))]
            public UserProfileEntity? UserProfile { get; set; }

        /// <summary>
        /// Đánh dấu bài hát có phải là yêu thích hay không.
        /// Mặc định là false.
        /// </summary>
        public bool IsFavorite { get; set; }

        /// <summary>
        /// Lyrics content in LRC format (nullable).
        /// Lưu trực tiếp nội dung lyrics nếu có.
        /// </summary>
        public string? Lyrics { get; set; }

        /// <summary>
        /// Path to external .lrc file (nullable).
        /// Lưu đường dẫn đến file .lrc nếu có file riêng.
        /// </summary>
        [MaxLength(1000)]
        public string? LyricsPath { get; set; }
    }
}
