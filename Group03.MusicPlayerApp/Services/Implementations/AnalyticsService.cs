using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Group03.MusicPlayerApp.Data;
using Group03.MusicPlayerApp.Data.Entities;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Helpers;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Implementation cho analytics và thống kê.
    /// Owner: Thành viên 6 (Data & Intelligence Engineer)
    /// 
    /// TODO LIST:
    /// [Giai đoạn 2] Implement LogPlayHistoryAsync:
    ///   - Tạo PlayHistoryEntity mới
    ///   - Tăng PlayCount của SongEntity
    ///   - SaveChangesAsync()
    /// [Giai đoạn 2] Implement các query thống kê bằng LINQ + EF Core
    /// [Giai đoạn 3] Tối ưu: index database, cache kết quả thống kê
    /// </summary>
    public class AnalyticsService : IAnalyticsService
    {
        private readonly MusicPlayerDbContext _dbContext;
        
        public AnalyticsService(MusicPlayerDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        public async Task LogPlayHistoryAsync(int songId)
        {
            // TODO: Implement
            // 1. Tạo PlayHistoryEntity mới
            // 2. Tìm SongEntity và tăng PlayCount
            // 3. SaveChangesAsync()
            
            var history = new PlayHistoryEntity
            {
                SongId = songId,
                PlayedAt = DateTime.Now
            };
            _dbContext.PlayHistory.Add(history);
            
            // Tăng play count
            var song = await _dbContext.Songs.FindAsync(songId);
            if (song != null)
            {
                song.PlayCount++;
            }
            
            await _dbContext.SaveChangesAsync();
        }
        
        public async Task<List<Song>> GetMostPlayedSongsAsync(int count = 10)
        {
            // TODO: Implement query
            // SELECT TOP {count} * FROM Songs ORDER BY PlayCount DESC
            
            var entities = await _dbContext.Songs
                .OrderByDescending(s => s.PlayCount)
                .Take(count)
                .ToListAsync();
            
            return entities.Select(EntityModelMapper.ToModel).ToList();
        }
        
        public async Task<List<Song>> GetRecentlyPlayedAsync(int count = 10)
        {
            // TODO: Implement query
            // SELECT TOP {count} Songs.* FROM PlayHistory 
            // JOIN Songs ON ... 
            // ORDER BY PlayedAt DESC
            
            var recentHistoryIds = await _dbContext.PlayHistory
                .OrderByDescending(h => h.PlayedAt)
                .Take(count)
                .Select(h => h.SongId)
                .Distinct()
                .ToListAsync();
            
            var entities = await _dbContext.Songs
                .Where(s => recentHistoryIds.Contains(s.Id))
                .ToListAsync();
            
            return entities.Select(EntityModelMapper.ToModel).ToList();
        }
        
        public async Task<Dictionary<string, int>> GetTopArtistsAsync(int count = 5)
        {
            // TODO: Implement query
            // SELECT Artist, SUM(PlayCount) FROM Songs 
            // GROUP BY Artist 
            // ORDER BY SUM(PlayCount) DESC
            
            var topArtists = await _dbContext.Songs
                .GroupBy(s => s.Artist)
                .Select(g => new { Artist = g.Key, TotalPlays = g.Sum(s => s.PlayCount) })
                .OrderByDescending(x => x.TotalPlays)
                .Take(count)
                .ToDictionaryAsync(x => x.Artist, x => x.TotalPlays);
            
            return topArtists;
        }
    }
}
