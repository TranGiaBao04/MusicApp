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
        private readonly Group03.MusicPlayerApp.Services.Contracts.IAuthService _authService;

        public LibraryService(MusicPlayerDbContext dbContext, Group03.MusicPlayerApp.Services.Contracts.IAuthService authService)
        {
            _dbContext = dbContext;
            _authService = authService;
        }

        // ==================== LIBRARY MANAGEMENT ====================

        public async Task<List<Song>> ImportSongsFromFolderAsync(
  string folderPath,
   IProgress<(int current, int total, string fileName)> progress = null,
  System.Threading.CancellationToken cancellationToken = default)
        {
            var songs = new List<Song>();

            try
            {
                // Kiểm tra folder có tồn tại không
                if (!Directory.Exists(folderPath))
                {
                    System.Diagnostics.Debug.WriteLine($"[ERROR] Folder không tồn tại: {folderPath}");
                    throw new DirectoryNotFoundException($"Folder không tồn tại: {folderPath}");
                }

                var files = Directory.GetFiles(folderPath, "*.mp3", SearchOption.AllDirectories);
                int total = files.Length;
                int current = 0;

                System.Diagnostics.Debug.WriteLine($"[INFO] Tìm thấy {total} file MP3 trong {folderPath}");

                // Báo cáo bắt đầu
                progress?.Report((0, total, "Starting import..."));

                // Tạo thư mục Covers nếu chưa có
                var coversFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Covers");
                if (!Directory.Exists(coversFolder))
                {
                    Directory.CreateDirectory(coversFolder);
                    System.Diagnostics.Debug.WriteLine($"[INFO] Đã tạo thư mục Covers: {coversFolder}");
                }

                foreach (var file in files)
                {
                    // Kiểm tra cancel
                    if (cancellationToken.IsCancellationRequested)
                    {
                        System.Diagnostics.Debug.WriteLine("[INFO] Import bị hủy bởi user");
                        break;
                    }

                    current++;

                    try
                    {
                        System.Diagnostics.Debug.WriteLine($"[INFO] Đang xử lý file: {file}");

                        // ✅ KIỂM TRA TRÙNG LẶP: File đã tồn tại trong database chưa?
                        var existingSong = await _dbContext.Songs
                              .FirstOrDefaultAsync(s => s.FilePath == file, cancellationToken);

                        if (existingSong != null)
                        {
                            System.Diagnostics.Debug.WriteLine($"[SKIP] File đã tồn tại trong database: {file}");
                            progress?.Report((current, total, $"SKIPPED: {Path.GetFileName(file)} (already exists)"));
                            continue; // Bỏ qua file này
                        }

                        var tagFile = TagLib.File.Create(file);
                        var song = new Song
                        {
                            Title = tagFile.Tag.Title ?? Path.GetFileNameWithoutExtension(file),
                            Artist = tagFile.Tag.FirstPerformer ?? "Unknown Artist",
                            Album = tagFile.Tag.Album ?? "Unknown Album",
                            Duration = tagFile.Properties.Duration,
                            FilePath = file,
                            DateAdded = DateTime.Now,
                            CoverArtPath = string.Empty // ← ĐẶT MẶC ĐỊNH LÀ EMPTY STRING
                        };

                        // ✅ EXTRACT COVER ART
                        try
                        {
                            var pictures = tagFile.Tag.Pictures;
                            if (pictures != null && pictures.Length > 0)
                            {
                                var picture = pictures[0];
                                var coverFileName = $"{Guid.NewGuid()}.jpg";
                                var coverPath = Path.Combine(coversFolder, coverFileName);

                                // Lưu ảnh vào thư mục Covers
                                File.WriteAllBytes(coverPath, picture.Data.Data);

                                // Set đường dẫn (ghi đè lên empty string)
                                song.CoverArtPath = coverPath;
                            }
                        }
                        catch (Exception coverEx)
                        {
                            // Không crash nếu không lấy được cover art
                            System.Diagnostics.Debug.WriteLine($"[WARN] Cover art error for {file}: {coverEx.Message}");
                        }

                        // ✅ TỰ ĐỘNG TÌM VÀ LOAD FILE .LRC
                        await TryLoadLyricsForSongAsync(file, song, folderPath, cancellationToken);

                        // Map và lưu vào database
                        var entity = EntityModelMapper.ToEntity(song);

                        // Gán owner (UserProfileId) cho bài hát mới
                        // Nếu có user đang đăng nhập thì dùng user đó; nếu không, fallback sang first user trong DB
                        int ownerId = _authService?.CurrentUser?.Id ?? 0;
                        if (ownerId == 0)
                        {
                            ownerId = await _dbContext.UserProfile.Select(u => u.Id).FirstOrDefaultAsync(cancellationToken);
                        }

                        if (ownerId == 0)
                        {
                            throw new InvalidOperationException("Không có user hợp lệ để gán owner cho bài hát. Vui lòng đăng nhập hoặc tạo user trước khi import.");
                        }

                        entity.UserProfileId = ownerId;

                        _dbContext.Songs.Add(entity);
                        songs.Add(song);

                        System.Diagnostics.Debug.WriteLine($"[SUCCESS] Đã thêm: {song.Title} - {song.Artist}");

                        // Báo cáo tiến độ
                        progress?.Report((current, total, Path.GetFileName(file)));
                    }
                    catch (TagLib.CorruptFileException corruptEx)
                    {
                        var errorMsg = $"{Path.GetFileName(file)} - File bị hỏng";
                        System.Diagnostics.Debug.WriteLine($"[ERROR] {errorMsg}: {corruptEx.Message}");
                        progress?.Report((current, total, $"ERROR: {errorMsg}"));
                    }
                    catch (TagLib.UnsupportedFormatException formatEx)
                    {
                        var errorMsg = $"{Path.GetFileName(file)} - Format không hỗ trợ";
                        System.Diagnostics.Debug.WriteLine($"[ERROR] {errorMsg}: {formatEx.Message}");
                        progress?.Report((current, total, $"ERROR: {errorMsg}"));
                    }
                    catch (Exception ex)
                    {
                        // Log lỗi nhưng tiếp tục import các file khác
                        System.Diagnostics.Debug.WriteLine($"[ERROR] Error importing {file}: {ex.Message}");
                        System.Diagnostics.Debug.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");

                        // Báo cáo lỗi qua progress
                        progress?.Report((current, total, $"ERROR: {Path.GetFileName(file)} - {ex.Message}"));
                    }
                }

                // Save tất cả vào database
                System.Diagnostics.Debug.WriteLine($"[INFO] Đang lưu {songs.Count} bài hát vào database...");

                try
                {
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    System.Diagnostics.Debug.WriteLine($"[SUCCESS] Đã lưu thành công {songs.Count} bài hát!");
                }
                catch (DbUpdateException dbEx)
                {
                    // Lỗi khi save database (duplicate, constraint violation, etc.)
                    System.Diagnostics.Debug.WriteLine($"[ERROR] Database save error: {dbEx.Message}");
                    System.Diagnostics.Debug.WriteLine($"[ERROR] Inner exception: {dbEx.InnerException?.Message}");

                    // Thông báo chi tiết cho user
                    throw new InvalidOperationException(
                          $"Không thể lưu vào database. Có thể do:\n" +
                             $"1. File đã được import trước đó\n" +
                          $"2. Đường dẫn file quá dài (> 450 ký tự)\n" +
                         $"3. Lỗi kết nối database\n\n" +
                      $"Chi tiết: {dbEx.InnerException?.Message ?? dbEx.Message}",
                  dbEx
                     );
                }

                return songs;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FATAL ERROR] Import failed: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[FATAL ERROR] Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<List<Song>> GetAllSongsAsync()
        {
            var entities = await _dbContext.Songs.ToListAsync();

            // If there is a current user, filter songs to that user's ownership
            var currentUserId = _authService?.CurrentUser?.Id ?? 0;
            if (currentUserId != 0)
            {
                entities = entities.Where(e => e.UserProfileId == currentUserId).ToList();
            }

            return entities.Select(EntityModelMapper.ToModel).ToList();
        }

        public async Task<List<Song>> SearchSongsAsync(string keyword)
        {
            // ✅ CẢI THIỆN: Tìm kiếm linh hoạt hơn
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await GetAllSongsAsync();
            }

            // Trim và lowercase để tìm kiếm không phân biệt hoa thường
            var searchTerm = keyword.Trim().ToLower();

            var entities = await _dbContext.Songs
    .Where(s =>
  EF.Functions.Like(s.Title.ToLower(), $"%{searchTerm}%") ||
       EF.Functions.Like(s.Artist.ToLower(), $"%{searchTerm}%") ||
           EF.Functions.Like(s.Album.ToLower(), $"%{searchTerm}%"))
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
            var playlistEntities = await _dbContext.Playlists
                 .Include(p => p.Songs)
            .ToListAsync();
            var playlists = playlistEntities
           .Select(EntityModelMapper.ToModel)
    .ToList();

            // If there is a current user, filter songs within each playlist to only those owned by the current user
            var currentUserId = _authService?.CurrentUser?.Id ?? 0;
            if (currentUserId != 0)
            {
                foreach (var pl in playlists)
                {
                    var filtered = pl.Songs?.Where(s => s.UserProfileId == currentUserId).ToList() ?? new List<Song>();
                    pl.Songs = new System.Collections.ObjectModel.ObservableCollection<Song>(filtered);
                }
            }

            return playlists;
        }

        public async Task<Playlist> CreatePlaylistAsync(string name)
        {
            //  THÊM: Lấy user hiện tại để gán owner
            int ownerId = _authService?.CurrentUser?.Id ?? 0;
            if (ownerId == 0)
            {
                // Fallback: lấy user đầu tiên trong DB
                ownerId = await _dbContext.UserProfile.Select(u => u.Id).FirstOrDefaultAsync();
            }

            if (ownerId == 0)
            {
                throw new InvalidOperationException("Không có user hợp lệ để tạo playlist. Vui lòng đăng nhập trước.");
            }

            var playlistEntity = new Data.Entities.PlaylistEntity
            {
                Name = name,
                Description = null,
                CreatedDate = DateTime.Now,
                Songs = new List<Data.Entities.SongEntity>(),
                UserProfileId = ownerId // ✅ GÁN OWNER
            };

            _dbContext.Playlists.Add(playlistEntity);
            await _dbContext.SaveChangesAsync();

            return EntityModelMapper.ToModel(playlistEntity);
        }

        public async Task DeletePlaylistAsync(int playlistId)
        {
            var playlist = await _dbContext.Playlists.FindAsync(playlistId);

            if (playlist == null)
            {
                throw new InvalidOperationException($"Playlist với ID {playlistId} không tồn tại.");
            }

            _dbContext.Playlists.Remove(playlist);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddSongToPlaylistAsync(int playlistId, Song song)
        {
            // ✅ DEBUG LOG
            System.Diagnostics.Debug.WriteLine(
                 $"[LibraryService] AddSongToPlaylistAsync called - PlaylistId: {playlistId}, SongId: {song.Id}, SongTitle: '{song.Title}'");

            var playlist = await _dbContext.Playlists
                  .Include(p => p.Songs)
             .FirstOrDefaultAsync(p => p.Id == playlistId);

            if (playlist == null)
            {
                System.Diagnostics.Debug.WriteLine($"[LibraryService] ERROR: Playlist {playlistId} not found");
                throw new InvalidOperationException($"Playlist với ID {playlistId} không tồn tại.");
            }

            System.Diagnostics.Debug.WriteLine($"[LibraryService] Found playlist: '{playlist.Name}' with {playlist.Songs.Count} songs");

            var songEntity = await _dbContext.Songs.FindAsync(song.Id);

            if (songEntity == null)
            {
                System.Diagnostics.Debug.WriteLine($"[LibraryService] ERROR: Song {song.Id} not found in database");
                throw new InvalidOperationException($"Bài hát với ID {song.Id} không tồn tại trong database. Title: '{song.Title}'");
            }

            System.Diagnostics.Debug.WriteLine($"[LibraryService] Found song entity: ID={songEntity.Id}, Title='{songEntity.Title}'");

            if (playlist.Songs.Any(s => s.Id == songEntity.Id))
            {
                System.Diagnostics.Debug.WriteLine($"[LibraryService] Song {songEntity.Id} already in playlist - skipping");
                return;
            }

            playlist.Songs.Add(songEntity);

            System.Diagnostics.Debug.WriteLine($"[LibraryService] Added song {songEntity.Id} to playlist {playlistId}. Saving changes...");

            await _dbContext.SaveChangesAsync();

            System.Diagnostics.Debug.WriteLine($"[LibraryService] Successfully saved. Playlist now has {playlist.Songs.Count} songs");
        }

        public async Task RemoveSongFromPlaylistAsync(int playlistId, int songId)
        {
            System.Diagnostics.Debug.WriteLine(
      $"[LibraryService] RemoveSongFromPlaylistAsync called - PlaylistId: {playlistId}, SongId: {songId}");

            var playlist = await _dbContext.Playlists
               .Include(p => p.Songs)
              .FirstOrDefaultAsync(p => p.Id == playlistId);

            if (playlist == null)
            {
                System.Diagnostics.Debug.WriteLine($"[LibraryService] ERROR: Playlist {playlistId} not found");
                throw new InvalidOperationException($"Playlist với ID {playlistId} không tồn tại.");
            }

            var songInPlaylist = playlist.Songs.FirstOrDefault(s => s.Id == songId);

            if (songInPlaylist == null)
            {
                System.Diagnostics.Debug.WriteLine($"[LibraryService] Song {songId} not in playlist - nothing to remove");
                return;
            }

            playlist.Songs.Remove(songInPlaylist);

            System.Diagnostics.Debug.WriteLine($"[LibraryService] Removed song {songId} from playlist {playlistId}. Saving changes...");

            await _dbContext.SaveChangesAsync();

            System.Diagnostics.Debug.WriteLine($"[LibraryService] Successfully saved. Playlist now has {playlist.Songs.Count} songs");
        }

        // ==================== HELPER METHODS ====================

        /// <summary>
        /// Tự động phát hiện encoding của file text.
     /// Ưu tiên: BOM → Heuristic analysis → UTF-8
        /// </summary>
        private System.Text.Encoding DetectFileEncoding(string filePath)
   {
        // Đọc 4 bytes đầu để check BOM (Byte Order Mark)
 byte[] bom = new byte[4];
            using (var file = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
           file.Read(bom, 0, 4);
       }

         // ✅ CHECK BOM (chính xác 100%)
  // UTF-8 BOM: EF BB BF
 if (bom[0] == 0xEF && bom[1] == 0xBB && bom[2] == 0xBF)
  {
 System.Diagnostics.Debug.WriteLine("[ENCODING] Detected UTF-8 with BOM");
                return System.Text.Encoding.UTF8;
 }

     // UTF-16 LE BOM: FF FE
            if (bom[0] == 0xFF && bom[1] == 0xFE)
 {
     System.Diagnostics.Debug.WriteLine("[ENCODING] Detected UTF-16 LE");
                return System.Text.Encoding.Unicode;
    }

   // UTF-16 BE BOM: FE FF
         if (bom[0] == 0xFE && bom[1] == 0xFF)
  {
            System.Diagnostics.Debug.WriteLine("[ENCODING] Detected UTF-16 BE");
    return System.Text.Encoding.BigEndianUnicode;
            }

            // UTF-32 LE BOM: FF FE 00 00
            if (bom[0] == 0xFF && bom[1] == 0xFE && bom[2] == 0x00 && bom[3] == 0x00)
  {
    System.Diagnostics.Debug.WriteLine("[ENCODING] Detected UTF-32 LE");
  return System.Text.Encoding.UTF32;
        }

    // ✅ KHÔNG CÓ BOM: Thử heuristic detection
            // Đọc toàn bộ file để phân tích
            byte[] buffer = File.ReadAllBytes(filePath);

      // Thử UTF-8 trước (phổ biến nhất)
   try
    {
         var utf8Text = System.Text.Encoding.UTF8.GetString(buffer);
     
          // Nếu decode UTF-8 OK và không có replacement char → UTF-8
    if (!utf8Text.Contains("�"))
     {
 // Kiểm tra thêm: có ký tự tiếng Việt hợp lệ không?
if (ContainsValidVietnamese(utf8Text))
          {
    System.Diagnostics.Debug.WriteLine("[ENCODING] Detected UTF-8 (no BOM, valid Vietnamese)");
     return System.Text.Encoding.UTF8;
           }
            }
      }
     catch { }

 // Thử Windows-1258 (Vietnamese ANSI)
         try
          {
            var ansiText = System.Text.Encoding.GetEncoding(1258).GetString(buffer);
        
       if (ContainsValidVietnamese(ansiText) && !ansiText.Contains("�"))
        {
      System.Diagnostics.Debug.WriteLine("[ENCODING] Detected Windows-1258 (Vietnamese ANSI)");
    return System.Text.Encoding.GetEncoding(1258);
        }
       }
            catch { }

            // Fallback: Default system encoding
 System.Diagnostics.Debug.WriteLine("[ENCODING] Using Default system encoding");
         return System.Text.Encoding.Default;
        }

        /// <summary>
       /// Kiểm tra xem text có chứa ký tự tiếng Việt hợp lệ không
       /// </summary>
       private bool ContainsValidVietnamese(string text)
       {
          // Các ký tự tiếng Việt phổ biến (có dấu)
            char[] vietnameseChars = new[] 
 { 
           'à', 'á', 'ả', 'ã', 'ạ', 'ă', 'ằ', 'ắ', 'ẳ', 'ẵ', 'ặ',
                'â', 'ầ', 'ấ', 'ẩ', 'ẫ', 'ậ', 'đ', 'è', 'é', 'ẻ', 'ẽ', 'ẹ',
 'ê', 'ề', 'ế', 'ể', 'ễ', 'ệ', 'ì', 'í', 'ỉ', 'ĩ', 'ị',
      'ò', 'ó', 'ỏ', 'õ', 'ọ', 'ô', 'ồ', 'ố', 'ổ', 'ỗ', 'ộ',
     'ơ', 'ờ', 'ớ', 'ở', 'ỡ', 'ợ', 'ù', 'ú', 'ủ', 'ũ', 'ụ',
       'ư', 'ừ', 'ứ', 'ử', 'ữ', 'ự', 'ỳ', 'ý', 'ỷ', 'ỹ', 'ỵ',
                // Uppercase
 'À', 'Á', 'Ả', 'Ã', 'Ạ', 'Ă', 'Ằ', 'Ắ', 'Ẳ', 'Ẵ', 'Ặ',
    'Â', 'Ầ', 'Ấ', 'Ẩ', 'Ẫ', 'Ậ', 'Đ', 'È', 'É', 'Ẻ', 'Ẽ', 'Ẹ',
            'Ê', 'Ề', 'Ế', 'Ể', 'Ễ', 'Ệ', 'Ì', 'Í', 'Ỉ', 'Ĩ', 'Ị',
          'Ò', 'Ó', 'Ỏ', 'Õ', 'Ọ', 'Ô', 'Ồ', 'Ố', 'Ổ', 'Ỗ', 'Ộ',
     'Ơ', 'Ờ', 'Ớ', 'Ở', 'Ỡ', 'Ợ', 'Ù', 'Ú', 'Ủ', 'Ũ', 'Ụ',
     'Ư', 'Ừ', 'Ứ', 'Ử', 'Ữ', 'Ự', 'Ỳ', 'Ý', 'Ỷ', 'Ỹ', 'Ỵ'
  };

 // Nếu có ít nhất 3 ký tự tiếng Việt → valid
     int count = 0;
   foreach (char c in text)
            {
    if (vietnameseChars.Contains(c))
           {
      count++;
      if (count >= 3) return true;
        }
  }

            return false;
        }

        /// <summary>
        /// Tìm và load lyrics từ file .lrc có tên tương ứng hoặc nằm trong thư mục Lyrics.
        /// </summary>
        private async Task TryLoadLyricsForSongAsync(string mp3Path, Song song, string importRoot, System.Threading.CancellationToken cancellationToken)
        {
            try
            {
                var lyricsPath = FindLyricsFile(mp3Path, importRoot);
                if (string.IsNullOrEmpty(lyricsPath))
                {
                    System.Diagnostics.Debug.WriteLine($"[INFO] No .lrc file found for: {mp3Path}");
                    return;
                }

                var detectedEncoding = DetectFileEncoding(lyricsPath);
                System.Diagnostics.Debug.WriteLine($"[INFO] Detected encoding: {detectedEncoding.EncodingName} for {lyricsPath}");

                var lrcContent = await File.ReadAllTextAsync(lyricsPath, detectedEncoding, cancellationToken);

                if (string.IsNullOrWhiteSpace(lrcContent))
                {
                    System.Diagnostics.Debug.WriteLine($"[WARN] Lyrics file is empty: {lyricsPath}");
                    return;
                }

                song.Lyrics = lrcContent;
                song.LyricsPath = lyricsPath;
                System.Diagnostics.Debug.WriteLine($"[SUCCESS] Loaded lyrics from: {lyricsPath}");
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception lrcEx)
            {
                System.Diagnostics.Debug.WriteLine($"[WARN] Lyrics loading error for {mp3Path}: {lrcEx.Message}");
            }
        }

        /// <summary>
        /// Tìm file lyrics có tên trùng với mp3 trong thư mục hiện tại hoặc folder Lyrics (tại file hoặc gốc).
        /// </summary>
        private string? FindLyricsFile(string mp3Path, string importRoot)
        {
            if (string.IsNullOrEmpty(mp3Path)) return null;
            var trackName = Path.GetFileNameWithoutExtension(mp3Path);
            if (string.IsNullOrEmpty(trackName)) return null;

            var parentDir = Path.GetDirectoryName(mp3Path);
            var candidateDirs = new List<string>();
            if (!string.IsNullOrEmpty(parentDir))
            {
                candidateDirs.Add(parentDir);
                candidateDirs.Add(Path.Combine(parentDir, "Lyrics"));
            }

            if (!string.IsNullOrEmpty(importRoot))
            {
                candidateDirs.Add(Path.Combine(importRoot, "Lyrics"));
            }

            foreach (var dir in candidateDirs.Where(d => !string.IsNullOrEmpty(d)))
            {
                var candidate = Path.Combine(dir!, $"{trackName}.lrc");
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            if (!string.IsNullOrEmpty(importRoot))
            {
                var lyricsRoot = Path.Combine(importRoot, "Lyrics");
                if (Directory.Exists(lyricsRoot))
                {
                    var match = Directory.GetFiles(lyricsRoot, $"{trackName}.lrc", SearchOption.AllDirectories).FirstOrDefault();
                    if (!string.IsNullOrEmpty(match))
                    {
                        return match;
                    }
                }
            }

            return null;
        }
  }
}
