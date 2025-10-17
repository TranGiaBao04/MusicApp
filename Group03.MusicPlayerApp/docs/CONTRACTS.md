# 📐 SERVICE CONTRACTS – MusicPlayerApp

Tóm tắt các interface, input/output, events, và tiêu chí chấp nhận (acceptance) để các bên làm độc lập mà vẫn khớp nhau.

## IAudioPlayerService
- Properties: `IsPlaying: bool`, `Duration: TimeSpan`, `Position: TimeSpan`, `Volume: float (0..1)`
- Methods: `Task LoadAsync(string filePath)`, `Play()`, `Pause()`, `Stop()`, `float[] GetFFTData()`
- Events: `PositionChanged(object sender, TimeSpan position)`, `PlaybackFinished(object sender, EventArgs e)`
- Acceptance:
  - Sau `LoadAsync`, `Duration > 0`; `Position = 0`
  - `Play()` → IsPlaying=true; `Pause()` → IsPlaying=false; `Stop()` → Position=0
  - `PositionChanged` tick ~100ms khi Playing; `PlaybackFinished` khi hết bài

## IPlaybackLogicService
- Properties: `CurrentSong: Song`, `Queue: List<Song>`
- Methods: `SetQueue(List<Song>)`, `GetNextSong()`, `GetPreviousSong()`, `Shuffle()`, `SetRepeatMode(RepeatMode)`
- Acceptance: chuyển bài đúng theo mode None/One/All; Shuffle không lặp liên tiếp bài hiện tại nếu có thể

## ILibraryService
- Methods:
  - `Task<List<Song>> ImportSongsFromFolderAsync(string folderPath)`
  - `Task<List<Song>> GetAllSongsAsync()`
  - `Task<List<Song>> SearchSongsAsync(string keyword)`
  - `Task DeleteSongAsync(int songId)`
  - Playlist: `GetAllPlaylistsAsync()`, `CreatePlaylistAsync(string name)`, `AddSongToPlaylistAsync(int playlistId, Song song)`, `RemoveSongFromPlaylistAsync(int playlistId, int songId)`
- Acceptance: Import được *.mp3; metadata có Title/Artist/Album/Duration/FilePath; playlist CRUD hoạt động

## IAnalyticsService
- Methods: `LogPlayHistoryAsync(int songId)`, `GetMostPlayedSongsAsync(int n)`, `GetRecentlyPlayedAsync(int n)`, `GetTopArtistsAsync(int n)`
- Acceptance: Tăng `PlayCount` khi log; trả về top đúng theo số lượng

---

## Data Shapes
- `Song`: Id, Title, Artist, Album, Duration (TimeSpan), FilePath, CoverArtPath, PlayCount, DateAdded
- `SongEntity`: Id, Title, Artist, FilePath, DurationTicks (long), PlayCount
- Mapping: `Duration = TimeSpan.FromTicks(DurationTicks)`

---

## Notes & Conventions
- Thống nhất `PositionChanged` dùng TimeSpan để dễ bind; nếu UI cần giây, dùng converter
- Các service không tham chiếu UI (không WPF types trong Services)
- Đặt exceptions có thông điệp rõ, không crash UI; log qua Debug/Trace
