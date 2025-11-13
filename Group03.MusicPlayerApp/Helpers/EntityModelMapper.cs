using System;
using System.Collections.ObjectModel;
using Group03.MusicPlayerApp.Data.Entities;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Helpers
{
    /// <summary>
    /// Helper class để chuyển đổi giữa Model (UI) và Entity (Database).
    /// Owner: Thành viên 1 + Thành viên 6 (phối hợp)
    /// 
    /// LÝ DO TẠO RIÊNG:
    /// - Model: dùng cho UI binding (có INotifyPropertyChanged)
    /// - Entity: dùng cho database (có DataAnnotations, không có INPC)
    /// - Tách riêng để tuân thủ SRP: Service không chứa logic mapping rối
    /// 
    /// VÍ DỤ SỬ DỤNG:
    /// var song = EntityModelMapper.ToModel(songEntity);
    /// var entity = EntityModelMapper.ToEntity(song);
    /// </summary>
    public static class EntityModelMapper
    {
        // ==================== SONG MAPPING ====================

        /// <summary>
        /// Chuyển SongEntity (database) sang Song (UI model).
        /// </summary>
        public static Song ToModel(SongEntity entity)
        {
            if (entity == null) return null;

            return new Song
            {
                Id = entity.Id,
                Title = entity.Title,
                Artist = entity.Artist,
                Album = entity.Album,
                Duration = TimeSpan.FromTicks(entity.DurationTicks), // ⚠️ Quan trọng: convert Ticks
                FilePath = entity.FilePath,
                CoverArtPath = entity.CoverArtPath,
                PlayCount = entity.PlayCount,
                DateAdded = entity.DateAdded,
                IsFavorite = entity.IsFavorite, // ✅ Map IsFavorite
                Lyrics = entity.Lyrics, // ✅ Map Lyrics
                LyricsPath = entity.LyricsPath // ✅ Map LyricsPath
                ,
                UserProfileId = entity.UserProfileId
            };
        }

        /// <summary>
        /// Chuyển Song (UI model) sang SongEntity (database).
        /// </summary>
        public static SongEntity ToEntity(Song model)
        {
            if (model == null) return null;

            return new SongEntity
            {
                Id = model.Id,
                Title = model.Title,
                Artist = model.Artist,
                Album = model.Album,
                DurationTicks = model.Duration.Ticks, // ⚠️ Quan trọng: convert sang Ticks
                FilePath = model.FilePath,
                CoverArtPath = model.CoverArtPath,
                PlayCount = model.PlayCount,
                DateAdded = model.DateAdded,
                IsFavorite = model.IsFavorite, // ✅ Map IsFavorite
                Lyrics = model.Lyrics, // ✅ Map Lyrics
                LyricsPath = model.LyricsPath // ✅ Map LyricsPath
            };
        }

        // ==================== PLAYLIST MAPPING ====================
        // TODO: Thêm ToModel/ToEntity cho Playlist nếu cần
        public static Playlist ToModel(PlaylistEntity entity)
        {
            if (entity == null) return null;

            var model = new Playlist
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                CreatedDate = entity.CreatedDate,
                Songs = new ObservableCollection<Song>(
                    (entity.Songs ?? Enumerable.Empty<SongEntity>()).Select(ToModel).Where(s => s != null)
                )
            };
            return model;
        }

        // ==================== USER PROFILE MAPPING ====================

        /// <summary>
        /// Chuyển UserProfileEntity (database) sang UserProfile (UI model).
        /// </summary>
        public static UserProfile ToModel(UserProfileEntity entity)
        {
            if (entity == null) return null;

            return new UserProfile
            {
                Id = entity.Id,
                Username = entity.Username,
                DisplayName = entity.DisplayName,
                Email = entity.Email,
                AvatarPath = entity.AvatarPath,
                Bio = entity.Bio,
                TotalSongs = entity.TotalSongs,
                TotalPlaylists = entity.TotalPlaylists,
                TotalListeningHours = entity.TotalListeningHours,
                CreatedDate = entity.CreatedDate,
                LastUpdated = entity.LastUpdated
            };
        }

        /// <summary>
        /// Chuyển UserProfile (UI model) sang UserProfileEntity (database).
        /// </summary>
        public static UserProfileEntity ToEntity(UserProfile model)
        {
            if (model == null) return null;

            return new UserProfileEntity
            {
                Id = model.Id,
                DisplayName = model.DisplayName,
                Email = model.Email,
                AvatarPath = model.AvatarPath,
                Bio = model.Bio,
                TotalSongs = model.TotalSongs,
                TotalPlaylists = model.TotalPlaylists,
                TotalListeningHours = model.TotalListeningHours,
                CreatedDate = model.CreatedDate,
                LastUpdated = DateTime.Now // Update timestamp khi save
            };
        }

        // ==================== APP SETTINGS MAPPING ====================

        /// <summary>
        /// Chuyển AppSettingsEntity (database) sang AppSettings (UI model).
        /// </summary>
        public static AppSettings ToModel(AppSettingsEntity entity)
        {
            if (entity == null) return null;

            return new AppSettings
            {
                Id = entity.Id,
                Theme = entity.Theme,
                Language = entity.Language,
                FontSize = entity.FontSize,
                DefaultVolume = entity.DefaultVolume,
                AutoPlay = entity.AutoPlay,
                CrossfadeDuration = entity.CrossfadeDuration,
                VisualizerStyle = entity.VisualizerStyle,
                VisualizerColor = entity.VisualizerColor,
                VisualizerSensitivity = entity.VisualizerSensitivity,
                DefaultMusicFolder = entity.DefaultMusicFolder,
                AutoScanOnStartup = entity.AutoScanOnStartup,
                LastUpdated = entity.LastUpdated
            };
        }

        /// <summary>
        /// Chuyển AppSettings (UI model) sang AppSettingsEntity (database).
        /// </summary>
        public static AppSettingsEntity ToEntity(AppSettings model)
        {
            if (model == null) return null;

            return new AppSettingsEntity
            {
                Id = model.Id,
                Theme = model.Theme,
                Language = model.Language,
                FontSize = model.FontSize,
                DefaultVolume = model.DefaultVolume,
                AutoPlay = model.AutoPlay,
                CrossfadeDuration = model.CrossfadeDuration,
                VisualizerStyle = model.VisualizerStyle,
                VisualizerColor = model.VisualizerColor,
                VisualizerSensitivity = model.VisualizerSensitivity,
                DefaultMusicFolder = model.DefaultMusicFolder,
                AutoScanOnStartup = model.AutoScanOnStartup,
                LastUpdated = DateTime.Now // Update timestamp khi save
            };
        }
    }
}
