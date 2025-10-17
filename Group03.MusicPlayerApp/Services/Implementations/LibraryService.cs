using System;
using System.Collections.Generic;
using System.IO;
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
    /// Implementation cho quản lý thư viện nhạc và playlist.
    /// Owner: Thành viên 1 (Team Lead & Backend Architect)
    /// 
    /// TODO LIST:
    /// [Giai đoạn 1] Tạo interface và mock data
    /// [Giai đoạn 2] Implement import:
    ///   - Duyệt folder tìm *.mp3
    ///   - Dùng TagLib.File.Create() để đọc metadata
    ///   - Map Song → SongEntity và lưu vào DbContext
    ///   - Xử lý lỗi file hỏng (try-catch per file)
    /// [Giai đoạn 2] Implement CRUD playlist
    /// [Giai đoạn 3] Tối ưu: Batch insert, transaction, progress reporting
    /// </summary>
    public class LibraryService : ILibraryService
    {
        private readonly MusicPlayerDbContext _dbContext;
        
        public LibraryService(MusicPlayerDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        // ==================== LIBRARY MANAGEMENT ====================
        
        public async Task<List<Song>> ImportSongsFromFolderAsync(string folderPath)
        {
            // TODO: Implement import logic
            // 1. Dùng Directory.GetFiles(folderPath, "*.mp3", SearchOption.AllDirectories)
            // 2. Với mỗi file:
            //    - TagLib.File.Create(file) để đọc metadata
            //    - Tạo Song object
            //    - Map Song → SongEntity bằng EntityModelMapper
            //    - Add vào DbContext
            // 3. SaveChangesAsync()
            // 4. Trả về danh sách Song đã import
            
            var songs = new List<Song>();
            var files = Directory.GetFiles(folderPath, "*.mp3", SearchOption.AllDirectories);
            
            foreach (var file in files)
            {
                try
                {
                    var tagFile = TagLib.File.Create(file);
                    var song = new Song
                    {
                        Title = tagFile.Tag.Title ?? Path.GetFileNameWithoutExtension(file),
                        Artist = tagFile.Tag.FirstPerformer ?? "Unknown Artist",
                        Album = tagFile.Tag.Album ?? "Unknown Album",
                        Duration = tagFile.Properties.Duration,
                        FilePath = file,
                        DateAdded = DateTime.Now
                    };
                    
                    // Map và lưu vào database
                    var entity = EntityModelMapper.ToEntity(song);
                    _dbContext.Songs.Add(entity);
                    songs.Add(song);
                }
                catch (Exception ex)
                {
                    // Log lỗi nhưng tiếp tục import các file khác
                    System.Diagnostics.Debug.WriteLine($"Error importing {file}: {ex.Message}");
                }
            }
            
            await _dbContext.SaveChangesAsync();
            return songs;
        }
        
        public async Task<List<Song>> GetAllSongsAsync()
        {
            var entities = await _dbContext.Songs.ToListAsync();
            return entities.Select(EntityModelMapper.ToModel).ToList();
        }
        
        public async Task<List<Song>> SearchSongsAsync(string keyword)
        {
            var entities = await _dbContext.Songs
                .Where(s => s.Title.Contains(keyword) || s.Artist.Contains(keyword))
                .ToListAsync();
            return entities.Select(EntityModelMapper.ToModel).ToList();
        }
        
        public async Task DeleteSongAsync(int songId)
        {
            var entity = await _dbContext.Songs.FindAsync(songId);
            if (entity != null)
            {
                _dbContext.Songs.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }
        
        // ==================== PLAYLIST MANAGEMENT ====================
        
        public async Task<List<Playlist>> GetAllPlaylistsAsync()
        {
            // TODO: Implement
            throw new NotImplementedException();
        }
        
        public async Task<Playlist> CreatePlaylistAsync(string name)
        {
            // TODO: Implement
            throw new NotImplementedException();
        }
        
        public async Task AddSongToPlaylistAsync(int playlistId, Song song)
        {
            // TODO: Implement
            throw new NotImplementedException();
        }
        
        public async Task RemoveSongFromPlaylistAsync(int playlistId, int songId)
        {
            // TODO: Implement
            throw new NotImplementedException();
        }
    }
}
