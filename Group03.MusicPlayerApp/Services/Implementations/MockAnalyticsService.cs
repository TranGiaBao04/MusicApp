using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Mock implementation của IAnalyticsService ?? test UI mà không cần database.
    /// Trả về empty list hoặc success.
    /// Owner: TV3 (Testing)
    /// </summary>
    public class MockAnalyticsService : IAnalyticsService
    {
        public Task LogPlayHistoryAsync(int songId)
        {
            // Giả lập log thành công
            return Task.CompletedTask;
        }

        public Task<List<Song>> GetMostPlayedSongsAsync(int count = 10)
        {
            return Task.FromResult(new List<Song>());
        }

        public Task<List<Song>> GetRecentlyPlayedAsync(int count = 10)
        {
            return Task.FromResult(new List<Song>());
        }

        public Task<Dictionary<string, int>> GetTopArtistsAsync(int count = 5)
        {
            return Task.FromResult(new Dictionary<string, int>());
        }
    }
}
