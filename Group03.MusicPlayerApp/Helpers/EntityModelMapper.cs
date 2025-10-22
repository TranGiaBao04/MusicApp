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
                DateAdded = entity.DateAdded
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
                DateAdded = model.DateAdded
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
    }
}
