using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Group03.MusicPlayerApp.Data.Entities
{
    /// <summary>
    /// Entity cho lịch sử phát nhạc trong database.
    /// Map với bảng "PlayHistory" trong SQLite.
    /// Owner: Thành viên 6 (Data & Intelligence Engineer)
    /// 
    /// Mục đích: Theo dõi các bài hát đã được phát để thống kê.
    /// </summary>
    [Table("PlayHistory")]
    public class PlayHistoryEntity
    {
        /// <summary>
        /// Primary key tự động tăng.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        /// <summary>
        /// Foreign key trỏ đến SongEntity.
        /// </summary>
        [Required]
        public int SongId { get; set; }
        
        /// <summary>
        /// Navigation property (optional, để EF Core tự động join).
        /// </summary>
        [ForeignKey(nameof(SongId))]
        public SongEntity Song { get; set; }
        
        /// <summary>
        /// Thời điểm bài hát được phát.
        /// </summary>
        [Required]
        public DateTime PlayedAt { get; set; }
        
        /// <summary>
        /// Thời gian nghe (giây) - optional, để thống kê user nghe hết bài hay không.
        /// </summary>
        public int ListenDurationSeconds { get; set; }
    }
}
