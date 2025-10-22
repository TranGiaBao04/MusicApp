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
        
        /// <summary>
        /// Lấy tất cả playlist từ database kèm theo danh sách bài hát.
        /// </summary>
        public async Task<List<Playlist>> GetAllPlaylistsAsync()
        {
            // BƯỚC 1: Query database với EAGER LOADING
            // .Include(p => p.Songs) = JOIN với bảng Songs qua bảng trung gian PlaylistSongs
            // Nếu không Include → p.Songs sẽ null → EntityModelMapper.ToModel() crash
            var playlistEntities = await _dbContext.Playlists
                .Include(p => p.Songs)  // ← QUAN TRỌNG: Load luôn Songs
                .ToListAsync();
            
            // BƯỚC 2: Chuyển đổi Entity → Model
            // PlaylistEntity không có INotifyPropertyChanged → không bind được với UI
            // Playlist (Model) có INPC → UI tự động update khi data thay đổi
            var playlists = playlistEntities
                .Select(EntityModelMapper.ToModel)
                .ToList();
            
            return playlists;
        }
        
        /// <summary>
        /// Tạo playlist mới với tên cho trước.
        /// </summary>
        public async Task<Playlist> CreatePlaylistAsync(string name)
        {
            // BƯỚC 1: Tạo PlaylistEntity mới
            var playlistEntity = new Data.Entities.PlaylistEntity
            {
                // Id không cần set → SQL Server tự tăng
                Name = name,
                Description = null,  // Mặc định null, user có thể sửa sau
                CreatedDate = DateTime.Now,
                Songs = new List<Data.Entities.SongEntity>()  // Collection rỗng
            };
            
            // BƯỚC 2: Add vào DbContext (chưa lưu vào DB)
            // Lúc này entity ở state "Added" - chờ SaveChanges
            _dbContext.Playlists.Add(playlistEntity);
            
            // BƯỚC 3: Commit transaction - INSERT INTO database
            // Sau lệnh này, playlistEntity.Id sẽ có giá trị (do SQL Server gen)
            await _dbContext.SaveChangesAsync();
            
            // BƯỚC 4: Chuyển Entity → Model và trả về
            return EntityModelMapper.ToModel(playlistEntity);
        }
        
        /// <summary>
        /// Xóa playlist khỏi database.
        /// </summary>
        public async Task DeletePlaylistAsync(int playlistId)
        {
            // BƯỚC 1: Tìm playlist trong database
            var playlist = await _dbContext.Playlists.FindAsync(playlistId);
            
            if (playlist == null)
            {
                throw new InvalidOperationException($"Playlist với ID {playlistId} không tồn tại.");
            }
            
            // BƯỚC 2: Remove entity → track state = Deleted
            _dbContext.Playlists.Remove(playlist);
            
            // BƯỚC 3: Commit transaction
            // DELETE FROM Playlists WHERE Id = @playlistId
            // EF Core tự động xóa records trong PlaylistSongs (cascade delete)
            await _dbContext.SaveChangesAsync();
        }
        
        /// <summary>
        /// Thêm bài hát vào playlist (Many-to-Many relationship).
        /// </summary>
        public async Task AddSongToPlaylistAsync(int playlistId, Song song)
        {
            // BƯỚC 1: Tìm playlist trong database
            // .Include(p => p.Songs) → load collection Songs để kiểm tra + modify
            var playlist = await _dbContext.Playlists
                .Include(p => p.Songs)
                .FirstOrDefaultAsync(p => p.Id == playlistId);
            
            if (playlist == null)
            {
                throw new InvalidOperationException($"Playlist với ID {playlistId} không tồn tại.");
            }
            
            // BƯỚC 2: Tìm SongEntity trong database
            // Song (Model) → cần tìm SongEntity tương ứng trong DB
            var songEntity = await _dbContext.Songs.FindAsync(song.Id);
            
            if (songEntity == null)
            {
                throw new InvalidOperationException($"Bài hát với ID {song.Id} không tồn tại.");
            }
            
            // BƯỚC 3: Kiểm tra trùng lặp
            // Nếu bài hát đã có trong playlist → không thêm nữa
            if (playlist.Songs.Any(s => s.Id == songEntity.Id))
            {
                return; // Bài hát đã có rồi, không làm gì
            }
            
            // BƯỚC 4: Thêm bài hát vào playlist
            // EF Core tự động track relationship → INSERT vào PlaylistSongs
            playlist.Songs.Add(songEntity);
            
            // BƯỚC 5: Commit transaction
            // INSERT INTO PlaylistSongs (PlaylistId, SongId) VALUES (@playlistId, @songId)
            await _dbContext.SaveChangesAsync();
        }
        
        /// <summary>
        /// Xóa bài hát khỏi playlist (chỉ xóa relationship, không xóa Song entity).
        /// </summary>
        public async Task RemoveSongFromPlaylistAsync(int playlistId, int songId)
        {
            // BƯỚC 1: Tìm playlist kèm Songs
            var playlist = await _dbContext.Playlists
                .Include(p => p.Songs)
                .FirstOrDefaultAsync(p => p.Id == playlistId);
            
            if (playlist == null)
            {
                throw new InvalidOperationException($"Playlist với ID {playlistId} không tồn tại.");
            }
            
            // BƯỚC 2: Tìm bài hát trong collection Songs của playlist
            // ⚠️ QUAN TRỌNG: Tìm trong playlist.Songs, KHÔNG phải _dbContext.Songs
            var songInPlaylist = playlist.Songs.FirstOrDefault(s => s.Id == songId);
            
            if (songInPlaylist == null)
            {
                // Bài hát không có trong playlist → không làm gì
                return;
            }
            
            // BƯỚC 3: Remove khỏi collection
            // EF Core tự động track → DELETE FROM PlaylistSongs WHERE PlaylistId=? AND SongId=?
            // ⚠️ KHÔNG xóa Song khỏi bảng Songs → Song vẫn còn trong thư viện
            playlist.Songs.Remove(songInPlaylist);
            
            // BƯỚC 4: Commit transaction
            await _dbContext.SaveChangesAsync();
        }
    }
}
