using System.Collections.Generic;
using System.Threading.Tasks;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Services.Contracts
{
    /// <summary>
    /// Interface cho analytics và thống kê.
    /// Chịu trách nhiệm: Ghi lịch sử nghe nhạc, truy vấn top played/recent/artists.
    /// Owner: Thành viên 6 (Data & Intelligence Engineer)
    /// </summary>
    public interface IAnalyticsService
    {
        /// <summary>
        /// Ghi lại lịch sử khi bắt đầu phát một bài hát.
        /// Tự động tăng PlayCount của bài hát.
        /// </summary>
        /// <param name="songId">ID của bài hát</param>
        Task LogPlayHistoryAsync(int songId);
        
        /// <summary>
        /// Lấy danh sách bài hát được nghe nhiều nhất.
        /// </summary>
        /// <param name="count">Số lượng bài (mặc định 10)</param>
        Task<List<Song>> GetMostPlayedSongsAsync(int count = 10);
        
        /// <summary>
        /// Lấy danh sách bài hát nghe gần đây.
        /// </summary>
        /// <param name="count">Số lượng bài (mặc định 10)</param>
        Task<List<Song>> GetRecentlyPlayedAsync(int count = 10);
        
        /// <summary>
        /// Lấy top nghệ sĩ được nghe nhiều nhất.
        /// </summary>
        /// <param name="count">Số lượng nghệ sĩ (mặc định 5)</param>
        /// <returns>Dictionary với key=Artist, value=PlayCount</returns>
        Task<Dictionary<string, int>> GetTopArtistsAsync(int count = 5);
    }
}
