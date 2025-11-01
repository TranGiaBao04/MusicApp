using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Group03.MusicPlayerApp.Data;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Helpers;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Service quản lý bài hát yêu thích.
    /// Triển khai IFavoriteService.
    /// </summary>
    public class FavoriteService : IFavoriteService
    {
        private readonly MusicPlayerDbContext _dbContext;

        public FavoriteService(MusicPlayerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Lấy tất cả bài hát yêu thích từ database.
        /// </summary>
        public async Task<List<Song>> GetFavoriteSongsAsync()
        {
            try
            {
                var favoriteEntities = await _dbContext.Songs
               .Where(s => s.IsFavorite)
               .OrderByDescending(s => s.DateAdded)
              .ToListAsync();

                // Map entities sang models
                var favoriteSongs = favoriteEntities
                    .Select(EntityModelMapper.ToModel)
                   .ToList();

                return favoriteSongs;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FavoriteService] Error getting favorites: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Toggle trạng thái favorite của bài hát.
        /// </summary>
        public async Task<bool> ToggleFavoriteAsync(int songId)
        {
            try
            {
                var songEntity = await _dbContext.Songs.FindAsync(songId);
                if (songEntity == null)
                {
                    throw new InvalidOperationException($"Song with ID {songId} not found.");
                }

                // Toggle trạng thái
                songEntity.IsFavorite = !songEntity.IsFavorite;

                await _dbContext.SaveChangesAsync();

                return songEntity.IsFavorite;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FavoriteService] Error toggling favorite: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Thêm bài hát vào danh sách yêu thích.
        /// </summary>
        public async Task AddToFavoritesAsync(int songId)
        {
            try
            {
                var songEntity = await _dbContext.Songs.FindAsync(songId);
                if (songEntity == null)
                {
                    throw new InvalidOperationException($"Song with ID {songId} not found.");
                }

                if (!songEntity.IsFavorite)
                {
                    songEntity.IsFavorite = true;
                    await _dbContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FavoriteService] Error adding to favorites: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Xóa bài hát khỏi danh sách yêu thích.
        /// </summary>
        public async Task RemoveFromFavoritesAsync(int songId)
        {
            try
            {
                var songEntity = await _dbContext.Songs.FindAsync(songId);
                if (songEntity == null)
                {
                    throw new InvalidOperationException($"Song with ID {songId} not found.");
                }

                if (songEntity.IsFavorite)
                {
                    songEntity.IsFavorite = false;
                    await _dbContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FavoriteService] Error removing from favorites: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Kiểm tra bài hát có phải là favorite hay không.
        /// </summary>
        public async Task<bool> IsFavoriteAsync(int songId)
        {
            try
            {
                var songEntity = await _dbContext.Songs.FindAsync(songId);
                return songEntity?.IsFavorite ?? false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FavoriteService] Error checking favorite status: {ex.Message}");
                return false;
            }
        }
    }
}
