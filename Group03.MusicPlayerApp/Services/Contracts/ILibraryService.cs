using System.Collections.Generic;
using System.Threading.Tasks;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Services.Contracts
{
    /// <summary>
    /// Interface cho quản lý thư viện nhạc và playlist.
    /// Chịu trách nhiệm: Import nhạc từ folder, tìm kiếm, CRUD playlist.
    /// Owner: Thành viên 1 (Team Lead & Backend Architect)
    /// </summary>
    public interface ILibraryService
    {
        // ==================== LIBRARY MANAGEMENT ====================
        
        /// <summary>
        /// Import tất cả file nhạc (*.mp3) từ folder và các subfolder.
        /// Dùng TagLib# để đọc metadata (Title, Artist, Album, Duration).
        /// Lưu vào database qua DbContext.
        /// </summary>
        /// <param name="folderPath">Đường dẫn thư mục chứa nhạc</param>
        /// <returns>Danh sách các bài hát đã import thành công</returns>
        Task<List<Song>> ImportSongsFromFolderAsync(string folderPath);
        
        /// <summary>
        /// Lấy tất cả bài hát từ database.
        /// </summary>
        Task<List<Song>> GetAllSongsAsync();
        
        /// <summary>
        /// Tìm kiếm bài hát theo từ khóa (Title hoặc Artist).
        /// </summary>
        /// <param name="keyword">Từ khóa tìm kiếm</param>
        Task<List<Song>> SearchSongsAsync(string keyword);
        
        /// <summary>
        /// Xóa bài hát khỏi thư viện.
        /// </summary>
        /// <param name="songId">ID của bài hát cần xóa</param>
        Task DeleteSongAsync(int songId);
        
        // ==================== PLAYLIST MANAGEMENT ====================
        
        /// <summary>
        /// Lấy tất cả playlist từ database.
        /// </summary>
        Task<List<Playlist>> GetAllPlaylistsAsync();
        
        /// <summary>
        /// Tạo playlist mới.
        /// </summary>
        /// <param name="name">Tên playlist</param>
        /// <returns>Playlist vừa tạo</returns>
        Task<Playlist> CreatePlaylistAsync(string name);
        
        /// <summary>
        /// Xóa playlist.
        /// </summary>
        /// <param name="playlistId">ID của playlist cần xóa</param>
        Task DeletePlaylistAsync(int playlistId);
        
        /// <summary>
        /// Thêm bài hát vào playlist.
        /// </summary>
        /// <param name="playlistId">ID của playlist</param>
        /// <param name="song">Bài hát cần thêm</param>
        Task AddSongToPlaylistAsync(int playlistId, Song song);
        
        /// <summary>
        /// Xóa bài hát khỏi playlist.
        /// </summary>
        /// <param name="playlistId">ID của playlist</param>
        /// <param name="songId">ID của bài hát cần xóa</param>
        Task RemoveSongFromPlaylistAsync(int playlistId, int songId);
    }
}
