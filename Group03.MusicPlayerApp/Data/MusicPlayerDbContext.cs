using Group03.MusicPlayerApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace Group03.MusicPlayerApp.Data
{
    /// <summary>
    /// DbContext cho ứng dụng Music Player (sử dụng SQL Server).
    /// Owner: Thành viên 6 (Data & Intelligence Engineer)
    /// 
    /// HƯỚNG DẪN SỬ DỤNG:
    /// 1. Cài NuGet packages:
    /// -> Microsoft.EntityFrameworkCore (9.0.10)
    /// -> Microsoft.EntityFrameworkCore.Design (9.0.10)
    /// -> Microsoft.EntityFrameworkCore.SqlServer (9.0.10)
    /// -> Microsoft.EntityFrameworkCore.Tools (9.0.10)
    /// 
    /// 2. Tạo migration:
    ///    Add-Migration InitialCreate
    /// 
    /// 3. Tạo/Cập nhật database:
    ///    Update-Database
    /// 
    /// 4. Connection string được đọc từ (theo thứ tự ưu tiên):
    ///    - Biến môi trường MUSICPLAYERAPP_CONNECTION_STRING (cao nhất)
    ///    - appsettings.Local.json (không commit vào Git)
    ///    - appsettings.Development.json
    ///    - appsettings.json (mặc định - LocalDB)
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
        
        /// <summary>
        /// Bảng UserProfile - thông tin profile người dùng (chỉ 1 record).
        /// </summary>
        public DbSet<UserProfileEntity> UserProfile { get; set; }
        
        /// <summary>
        /// Bảng AppSettings - cài đặt ứng dụng (chỉ 1 record).
        /// </summary>
        public DbSet<AppSettingsEntity> AppSettings { get; set; }

        // ==================== CONSTRUCTOR ====================

        /// <summary>
        /// Constructor nhận DbContextOptions từ DI container.
        /// Connection string được cấu hình trong App.xaml.cs.
        /// </summary>
        public MusicPlayerDbContext(DbContextOptions<MusicPlayerDbContext> options)
            : base(options)
        {
            // Không cần khởi tạo gì thêm, EF Core sẽ tự quản lý DbSets

        }
        public MusicPlayerDbContext()
        {
        }

        // ==================== CONFIGURATION ====================

        private string GetConnectionString()
        {
            IConfiguration config = new ConfigurationBuilder()
                 .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", true, true)
                        .Build();
            var strConn = config["ConnectionStrings:MusicPlayerDb"];

            return strConn;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer(GetConnectionString());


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
                
                // Owner relationship: one UserProfile owns many Songs
                entity.HasOne(s => s.UserProfile)
                      .WithMany(u => u.Songs)
                      .HasForeignKey(s => s.UserProfileId)
                      .OnDelete(DeleteBehavior.Restrict); // tránh multiple cascade paths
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
                // EF Core 9.0 tự động tạo bảng trung gian (skip navigation)
                entity.HasMany(p => p.Songs)
                      .WithMany()
                      .UsingEntity(j => j.ToTable("PlaylistSongs")); // Tên bảng trung gian
                
            // Owner relationship: one UserProfile owns many Playlists
            entity.HasOne(p => p.UserProfile)
                .WithMany(u => u.Playlists)
                .HasForeignKey(p => p.UserProfileId)
                .OnDelete(DeleteBehavior.Restrict); // tránh multiple cascade paths
            });
            
            // ==================== USER PROFILE CONFIGURATION ====================
            modelBuilder.Entity<UserProfileEntity>(entity =>
            {
                // Seed default profile data (two sample users)
                entity.HasData(
                    new UserProfileEntity
                    {
                        Id = 1,
                        Username = "admin",
                        Password = "123",
                        DisplayName = "Admin User",
                        Email = "admin@musicplayer.com",
                        AvatarPath = "",
                        Bio = "Music Administrator",
                        IsLoggedIn = false,
                        CreatedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                        LastUpdated = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                    },
                    new UserProfileEntity
                    {
                        Id = 2,
                        Username = "user2",
                        Password = "pass2",
                        DisplayName = "User Two",
                        Email = "user2@musicplayer.com",
                        AvatarPath = "",
                        Bio = "Just another music fan",
                        IsLoggedIn = false,
                        CreatedDate = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                        LastUpdated = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc)
                    }
                );
            });
        
            // ==================== APP SETTINGS CONFIGURATION ====================
            modelBuilder.Entity<AppSettingsEntity>(entity =>
            {
                // Seed default settings
                entity.HasData(new AppSettingsEntity
                {
                    Id = 1,
                    Theme = "Dark",
                    Language = "vi-VN",
                    DefaultVolume = 0.5f,
                    LastUpdated = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                });
            });
        }
    }
}
