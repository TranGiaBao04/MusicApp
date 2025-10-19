using System;
using Microsoft.EntityFrameworkCore;
using Group03.MusicPlayerApp.Data.Entities;

namespace Group03.MusicPlayerApp.Data
{
    /// <summary>
    /// DbContext cho ứng dụng Music Player (sử dụng SQL Server khi phát triển trên máy dev).
    /// Owner: Thành viên 6 (Data & Intelligence Engineer)
    /// 
    /// HƯỚNG DẪN SỬ DỤNG:
    /// 1. Cài NuGet packages (SEARCH: Entity):
    /// -> Microsoft.EntityFrameworkCore
    /// -> Microsoft.EntityFrameworkCore.Design
    /// -> Microsoft.EntityFrameworkCore.SqlServer
    /// -> Microsoft.EntityFrameworkCore.Tools
    /// 
    /// 2. Tạo migration:
    ///    Add-Migration InitialCreate
    /// 
    /// 3. Tạo/Cập nhật database:
    ///    Update-Database
    /// 
    /// 4. Connection string mẫu (LocalDB):
    ///    Server=(localdb)\\MSSQLLocalDB;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True
    /// </summary>
    public class MusicPlayerDbContext : DbContext
    {
        // ==================== DBSETS ====================
        
        /// <summary>
        /// Bảng Songs - chứa tất cả bài hát trong thư viện.
        /// </summary>
        public DbSet<SongEntity> Songs { get; set; }
        
        /// <summary>
        /// Bảng PlayHistory - lịch sử phát nhạc.
        /// </summary>
        public DbSet<PlayHistoryEntity> PlayHistory { get; set; }
        
        /// <summary>
        /// Bảng Playlists - danh sách các playlist.
        /// </summary>
        public DbSet<PlaylistEntity> Playlists { get; set; }
        
        // ==================== CONFIGURATION ====================
        
        /// <summary>
        /// Cấu hình kết nối database (SQL Server - LocalDB by default).
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Ưu tiên lấy connection string từ biến môi trường để linh hoạt theo môi trường máy dev/QA/Prod
                // Tên biến: MUSICPLAYERAPP_CONNECTION_STRING
                // Nếu không có, fallback về LocalDB (dev-friendly, không cần cài SQL Server full)
                var envCs = Environment.GetEnvironmentVariable("MUSICPLAYERAPP_CONNECTION_STRING");
                var connectionString = string.IsNullOrWhiteSpace(envCs)
                    ? "Server=(localdb)\\MSSQLLocalDB;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True"
                    : envCs;

                optionsBuilder.UseSqlServer(connectionString);
            }
        }
        
        /// <summary>
        /// Cấu hình model (relationships, indexes, constraints).
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // ==================== SONG CONFIGURATION ====================
            modelBuilder.Entity<SongEntity>(entity =>
            {
                // Index để tìm kiếm nhanh theo Title và Artist
                entity.HasIndex(e => e.Title);
                entity.HasIndex(e => e.Artist);
                
                // FilePath phải unique (không cho import trùng file)
                entity.HasIndex(e => e.FilePath).IsUnique();
            });
            
            // ==================== PLAY HISTORY CONFIGURATION ====================
            modelBuilder.Entity<PlayHistoryEntity>(entity =>
            {
                // Foreign key relationship
                entity.HasOne(h => h.Song)
                      .WithMany()
                      .HasForeignKey(h => h.SongId)
                      .OnDelete(DeleteBehavior.Cascade); // Xóa bài hát → xóa lịch sử liên quan
                
                // Index để query nhanh theo ngày
                entity.HasIndex(e => e.PlayedAt);
            });
            
            // ==================== PLAYLIST CONFIGURATION ====================
            modelBuilder.Entity<PlaylistEntity>(entity =>
            {
                // Many-to-many relationship giữa Playlist và Song
                // EF Core 5+ tự động tạo bảng trung gian
                entity.HasMany(p => p.Songs)
                      .WithMany()
                      .UsingEntity(j => j.ToTable("PlaylistSongs")); // Tên bảng trung gian
            });
        }
    }
}
