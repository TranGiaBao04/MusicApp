using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using Microsoft.Win32;
using System.Text;
using System.Globalization;

namespace Group03.MusicPlayerApp.ViewModels
{
    /// <summary>
    /// ViewModel chịu trách nhiệm cho logic của LibraryView.
    /// Bao gồm: Hiển thị danh sách nhạc, Import nhạc từ thư mục.
    /// Owner: Thành viên 4 (Library UI)
    /// </summary>
    public class LibraryViewModel : ViewModelBase
    {
        // ==================== Private Fields ====================

        private readonly ILibraryService _libraryService;
        private readonly IFavoriteService _favoriteService;
        private readonly PlayerViewModel _playerViewModel;
        private readonly IPlaybackLogicService _playbackLogicService;
        private readonly IAuthService _authService;
        private ObservableCollection<Song> _allSongs;
        private ObservableCollection<Song> _filteredSongs;
        private string _statusMessage;
        private string _searchText;
        private string _currentSortBy = "Title";


        /// <summary>
        /// Danh sách TOÀN BỘ bài hát trong thư viện (nguồn dữ liệu gốc).
        /// </summary>
        public ObservableCollection<Song> AllSongs
        {
            get => _allSongs;
            set => SetProperty(ref _allSongs, value);
        }

        /// <summary>
        /// Danh sách bài hát sau khi đã lọc/tìm kiếm (bind vào UI).
        /// </summary>
        public ObservableCollection<Song> FilteredSongs
        {
            get => _filteredSongs;
            set => SetProperty(ref _filteredSongs, value);
        }

        /// <summary>
        /// Text tìm kiếm từ TextBox.
        /// </summary>
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    // Khi SearchText thay đổi, tự động filter
                    ApplySearchFilter();
                }
            }
        }

        /// <summary>
        /// Dòng trạng thái để thông báo cho người dùng (VD: "Đang import...")
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        /// <summary>
        /// User greeting text for display
        /// </summary>
        public string UserGreeting
        {
            get
            {
                var currentUser = _authService?.CurrentUser;
                // Show username next to avatar as requested
                return currentUser != null ? $"Hi {currentUser.Username}" : "Hi Guest";
            }
        }


        /// <summary>
        /// Command được bind với nút "Import Folder".
        /// </summary>
        public ICommand ImportFolderCommand { get; }

        /// <summary>
        /// Command được gọi khi ứng dụng khởi động để tải nhạc từ DB.
        /// </summary>
        public ICommand LoadAllSongsCommand { get; }

        /// <summary>
        /// Command để phát ngay một bài hát.
        /// </summary>
        public ICommand PlaySongCommand { get; }

        /// <summary>
        /// Command để thêm bài hát vào hàng đợi phát tiếp theo.
        /// </summary>
        public ICommand PlayNextCommand { get; }

        /// <summary>
        /// Command để mở vị trí file trong Windows Explorer.
        /// </summary>
        public ICommand OpenFileLocationCommand { get; }

        /// <summary>
        /// Command để sắp xếp danh sách bài hát.
        /// Parameter: "Title", "Artist", "Album", "Duration", "DateAdded"
        /// </summary>
        public ICommand SortCommand { get; }

        /// <summary>
        /// Command để thêm bài hát vào playlist.
        /// Mở dialog để chọn playlist.
        /// </summary>
        public ICommand AddToPlaylistCommand { get; }

        /// <summary>
        /// Command để thêm/xóa bài hát khỏi danh sách yêu thích.
        /// </summary>
        public ICommand AddToFavoriteCommand { get; }

        /// <summary>
        /// Command để xóa bài hát khỏi thư viện.
        /// </summary>
        public ICommand DeleteSongCommand { get; }

        // ==================== Constructor ====================

        /// <summary>
        /// Constructor này sẽ được Dependency Injection (trong App.xaml.cs) tự động gọi
        /// và "bơm" ILibraryService và PlayerViewModel vào.
        /// </summary>
        public LibraryViewModel(
            ILibraryService libraryService,
            IFavoriteService favoriteService,
            PlayerViewModel playerViewModel,
            IPlaybackLogicService playbackLogicService,
            IAuthService authService)
        {
            _libraryService = libraryService;
            _favoriteService = favoriteService;
            _playerViewModel = playerViewModel;
            _playbackLogicService = playbackLogicService;
            _authService = authService;

            // Khởi tạo
            AllSongs = new ObservableCollection<Song>();
            FilteredSongs = new ObservableCollection<Song>();
            SearchText = string.Empty;
            StatusMessage = "Khởi tạo...";

            // Khởi tạo các Commands
            ImportFolderCommand = new AsyncRelayCommand(ImportFolderAsync);
            LoadAllSongsCommand = new AsyncRelayCommand(LoadAllSongsAsync);

            // Commands cho các hành động trên bài hát
            PlaySongCommand = new RelayCommand<Song>(PlaySong);
            PlayNextCommand = new RelayCommand<Song>(PlayNext);
            OpenFileLocationCommand = new RelayCommand<Song>(OpenFileLocation);
            AddToPlaylistCommand = new RelayCommand<Song>(AddToPlaylist);
            AddToFavoriteCommand = new RelayCommand<Song>(AddToFavorite);

            // Command cho sắp xếp
            SortCommand = new RelayCommand<string>(SortBy);

            // Command cho xóa bài hát
            DeleteSongCommand = new RelayCommand<Song>(DeleteSong);

            // Subscribe to auth changes so UI (UserGreeting) updates when user logs in/out
            _authService.CurrentUserChanged += _ => OnPropertyChanged(nameof(UserGreeting));
        }

        /// <summary>
        /// MOCK DATA - Tạo dữ liệu mẫu để test UI
        /// TODO: Xóa method này sau khi test xong
        /// </summary>
        private void LoadMockData()
        {
            AllSongs.Add(new Song
            {
                Id = 1,
                Title = "Nơi Này Có Anh",
                Artist = "Sơn Tùng M-TP",
                Album = "m-tp M-TP",
                Duration = TimeSpan.FromMinutes(4).Add(TimeSpan.FromSeconds(35)),
                FilePath = "C:\\Music\\NoiNayCoAnh.mp3",
                CoverArtPath = "",
                PlayCount = 1520,
                DateAdded = DateTime.Now.AddDays(-30)
            });

            AllSongs.Add(new Song
            {
                Id = 2,
                Title = "Lạc Trôi",
                Artist = "Sơn Tùng M-TP",
                Album = "Lạc Trôi",
                Duration = TimeSpan.FromMinutes(4).Add(TimeSpan.FromSeconds(18)),
                FilePath = "C:\\Music\\LacTroi.mp3",
                CoverArtPath = "",
                PlayCount = 2840,
                DateAdded = DateTime.Now.AddDays(-25)
            });

            AllSongs.Add(new Song
            {
                Id = 3,
                Title = "Chúng Ta Của Hiện Tại",
                Artist = "Sơn Tùng M-TP",
                Album = "Sky Tour",
                Duration = TimeSpan.FromMinutes(5).Add(TimeSpan.FromSeconds(3)),
                FilePath = "C:\\Music\\ChungTaCuaHienTai.mp3",
                CoverArtPath = "",
                PlayCount = 3650,
                DateAdded = DateTime.Now.AddDays(-20)
            });

            AllSongs.Add(new Song
            {
                Id = 4,
                Title = "See Tình",
                Artist = "Hoàng Thùy Linh",
                Album = "Hoàng",
                Duration = TimeSpan.FromMinutes(3).Add(TimeSpan.FromSeconds(42)),
                FilePath = "C:\\Music\\SeeTinh.mp3",
                CoverArtPath = "",
                PlayCount = 4120,
                DateAdded = DateTime.Now.AddDays(-15)
            });

            AllSongs.Add(new Song
            {
                Id = 5,
                Title = "Ánh Sao Và Bầu Trời",
                Artist = "T.R.I",
                Album = "Những Bản Nhạc Chill",
                Duration = TimeSpan.FromMinutes(4).Add(TimeSpan.FromSeconds(58)),
                FilePath = "C:\\Music\\AnhSaoVaBauTroi.mp3",
                CoverArtPath = "",
                PlayCount = 890,
                DateAdded = DateTime.Now.AddDays(-10)
            });

            AllSongs.Add(new Song
            {
                Id = 6,
                Title = "Waiting For You",
                Artist = "MONO",
                Album = "Waiting For You",
                Duration = TimeSpan.FromMinutes(3).Add(TimeSpan.FromSeconds(28)),
                FilePath = "C:\\Music\\WaitingForYou.mp3",
                CoverArtPath = "",
                PlayCount = 1250,
                DateAdded = DateTime.Now.AddDays(-8)
            });

            AllSongs.Add(new Song
            {
                Id = 7,
                Title = "Em Của Ngày Hôm Qua",
                Artist = "Sơn Tùng M-TP",
                Album = "m-tp M-TP",
                Duration = TimeSpan.FromMinutes(4).Add(TimeSpan.FromSeconds(12)),
                FilePath = "C:\\Music\\EmCuaNgayHomQua.mp3",
                CoverArtPath = "",
                PlayCount = 5680,
                DateAdded = DateTime.Now.AddDays(-35)
            });

            AllSongs.Add(new Song
            {
                Id = 8,
                Title = "Hãy Trao Cho Anh",
                Artist = "Sơn Tùng M-TP ft. Snoop Dogg",
                Album = "Sky Tour",
                Duration = TimeSpan.FromMinutes(3).Add(TimeSpan.FromSeconds(45)),
                FilePath = "C:\\Music\\HayTraoChoAnh.mp3",
                CoverArtPath = "",
                PlayCount = 7250,
                DateAdded = DateTime.Now.AddDays(-40)
            });

            StatusMessage = $"Đã load {AllSongs.Count} bài hát mẫu (MOCK DATA)";

            // Hiển thị tất cả bài hát ban đầu
            ApplySearchFilter();
        }

        // ==================== Search/Filter Logic ====================

        /// <summary>
        /// Áp dụng bộ lọc tìm kiếm và sắp xếp.
        /// Tìm kiếm trong Title, Artist, và Album.
        /// ✅ CẢI THIỆN: Hỗ trợ tìm kiếm linh hoạt hơn, không phân biệt dấu tiếng Việt
        /// </summary>
        private void ApplySearchFilter()
        {
            IEnumerable<Song> filteredList;

            if (string.IsNullOrWhiteSpace(SearchText))
            {
                // Nếu không có text tìm kiếm, hiển thị tất cả
                filteredList = AllSongs;
            }
            else
            {
                // Tìm kiếm theo Title, Artist, hoặc Album (không phân biệt hoa thường)
                var searchLower = SearchText.Trim().ToLower();

                // ✅ CẢI THIỆN: Tìm kiếm linh hoạt hơn - loại bỏ dấu tiếng Việt khi search
                var searchNormalized = RemoveVietnameseDiacritics(searchLower);

                filteredList = AllSongs.Where(song =>
     {
         // Tìm kiếm thông thường (có dấu)
         bool normalMatch =
            song.Title?.ToLower().Contains(searchLower) == true ||
            song.Artist?.ToLower().Contains(searchLower) == true ||
            song.Album?.ToLower().Contains(searchLower) == true;

         // Tìm kiếm không dấu (để người dùng có thể gõ không dấu)
         bool normalizedMatch =
                  RemoveVietnameseDiacritics(song.Title?.ToLower() ?? "").Contains(searchNormalized) ||
  RemoveVietnameseDiacritics(song.Artist?.ToLower() ?? "").Contains(searchNormalized) ||
    RemoveVietnameseDiacritics(song.Album?.ToLower() ?? "").Contains(searchNormalized);

         return normalMatch || normalizedMatch;
     });
            }

            // Áp dụng sắp xếp
            filteredList = ApplySorting(filteredList);

            // Cập nhật FilteredSongs collection
            FilteredSongs.Clear();
            foreach (var song in filteredList)
            {
                FilteredSongs.Add(song);
            }

            // Cập nhật status message
            UpdateStatusMessage();
        }

        /// <summary>
        /// Loại bỏ dấu tiếng Việt để tìm kiếm linh hoạt hơn.
        /// VD: "Nhật ký của mẹ" → "nhat ky cua me"
        /// </summary>
        private string RemoveVietnameseDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            // Normalize về dạng FormD (tách ký tự gốc và dấu)
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                // Bỏ qua các ký tự dấu (NonSpacingMark)
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            // Chuyển đổi các ký tự đặc biệt tiếng Việt
            return stringBuilder.ToString()
     .Normalize(NormalizationForm.FormC)
      .Replace('đ', 'd')
        .Replace('Đ', 'D');
        }

        /// <summary>
        /// Áp dụng sắp xếp theo tiêu chí hiện tại.
        /// </summary>
        private IEnumerable<Song> ApplySorting(IEnumerable<Song> songs)
        {
            return _currentSortBy switch
            {
                "Title" => songs.OrderBy(s => s.Title),
                "Artist" => songs.OrderBy(s => s.Artist).ThenBy(s => s.Title),
                "Album" => songs.OrderBy(s => s.Album).ThenBy(s => s.Title),
                "Duration" => songs.OrderByDescending(s => s.Duration),
                "DateAdded" => songs.OrderByDescending(s => s.DateAdded),
                "PlayCount" => songs.OrderByDescending(s => s.PlayCount),
                _ => songs.OrderBy(s => s.Title)
            };
        }

        /// <summary>
        /// Sắp xếp danh sách bài hát theo tiêu chí.
        /// </summary>
        private void SortBy(string sortBy)
        {
            if (string.IsNullOrEmpty(sortBy)) return;

            _currentSortBy = sortBy;
            ApplySearchFilter(); // Áp dụng lại filter với sắp xếp mới

            string sortLabel = sortBy switch
            {
                "Title" => "Tên bài hát",
                "Artist" => "Nghệ sĩ",
                "Album" => "Album",
                "Duration" => "Thời lượng",
                "DateAdded" => "Ngày thêm",
                "PlayCount" => "Lượt phát",
                _ => sortBy
            };

            StatusMessage = $"Đã sắp xếp theo: {sortLabel}";
        }

        /// <summary>
        /// Cập nhật dòng trạng thái với số lượng bài hát hiển thị.
        /// </summary>
        private void UpdateStatusMessage()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                StatusMessage = $"Sẵn sàng. ({FilteredSongs.Count} bài hát trong thư viện)";
            }
            else
            {
                StatusMessage = $"Tìm thấy {FilteredSongs.Count} bài hát phù hợp với \"{SearchText}\"";
            }
        }

        // ==================== Logic của Commands ====================

        /// <summary>
        /// Được gọi khi ViewModel được load lần đầu (trong MainWindow.xaml.cs).
        /// Tải tất cả bài hát từ Database lên ObservableCollection.
        /// </summary>
        private async Task LoadAllSongsAsync()
        {
            StatusMessage = "Đang tải thư viện...";
            try
            {
                // Gọi service của Thành viên 1 (đã được implement)
                var songsFromDb = await _libraryService.GetAllSongsAsync();

                // Xóa danh sách cũ và nạp danh sách mới
                AllSongs.Clear();
                foreach (var song in songsFromDb)
                {
                    AllSongs.Add(song);
                }

                // Áp dụng bộ lọc để cập nhật FilteredSongs
                ApplySearchFilter();
            }
            catch (Exception ex)
            {
                // Báo lỗi nếu không kết nối được DB hoặc lỗi logic
                StatusMessage = $"Lỗi nghiêm trọng khi tải thư viện: {ex.Message}";
            }
        }

        /// <summary>
        /// Mở hộp thoại cho người dùng chọn thư mục và bắt đầu import.
        /// Được gọi bởi ImportFolderCommand.
        /// </summary>
        private async Task ImportFolderAsync()
        {
            // Dùng thư viện có sẵn của Windows để mở hộp thoại chọn thư mục
            var dialog = new OpenFolderDialog
            {
                Title = "Chọn thư mục chứa nhạc của bạn"
            };

            // Kiểm tra xem người dùng có bấm "OK" hay không
            if (dialog.ShowDialog() == true)
            {
                string folderPath = dialog.FolderName;
                // Tạo progress dialog
                var progressDialog = new Views.ImportProgressDialog
                {
                    Owner = Application.Current.MainWindow
                };

                // Tạo CancellationTokenSource để cancel
                var cts = new System.Threading.CancellationTokenSource();

                // Show dialog không blocking (non-modal)
                progressDialog.Show();

                try
                {
                    // Tạo Progress callback
                    var progress = new Progress<(int current, int total, string fileName)>(report =>
                    {
                        var (current, total, fileName) = report;

                        // Kiểm tra lỗi
                        if (fileName.StartsWith("ERROR:"))
                        {
                            var errorMsg = fileName.Substring(7); // Bỏ "ERROR: "
                            progressDialog.AddError(errorMsg);
                            progressDialog.UpdateProgress(current, total, "Processing...");
                        }
                        else
                        {
                            progressDialog.UpdateProgress(current, total, fileName);
                        }

                        // Kiểm tra cancel
                        if (progressDialog.IsCancelled && !cts.IsCancellationRequested)
                        {
                            cts.Cancel();
                        }
                    });

                    // Gọi service với progress callback (chạy trên background thread)
                    var importedSongs = await Task.Run(async () =>
                    {
                        return await _libraryService.ImportSongsFromFolderAsync(
                            folderPath,
                            progress,
                            cts.Token);
                    });

                    // Sau khi import xong, tải LẠI toàn bộ danh sách từ DB
                    await LoadAllSongsAsync();

                    // Hoàn thành
                    progressDialog.Complete(!cts.IsCancellationRequested, importedSongs.Count);
                    StatusMessage = $"✅ Import completed! Added {importedSongs.Count} songs.";
                }
                catch (UnauthorizedAccessException)
                {
                    progressDialog.Complete(false, 0);
                    Helpers.DialogHelper.ShowError(
                    "Không có quyền truy cập vào thư mục đã chọn.\n\nVui lòng chọn thư mục khác hoặc chạy ứng dụng với quyền Administrator.",
                "Lỗi truy cập"
              );
                    StatusMessage = "❌ Lỗi: Không có quyền truy cập.";
                }
                catch (System.IO.DirectoryNotFoundException)
                {
                    progressDialog.Complete(false, 0);
                    Helpers.DialogHelper.ShowError(
                       "Thư mục không tồn tại hoặc không thể truy cập.",
                     "Lỗi"
                    );
                    StatusMessage = "❌ Lỗi: Thư mục không tồn tại.";
                }
                catch (Exception ex)
                {
                    progressDialog.Complete(false, 0);
                    Helpers.DialogHelper.ShowError(
                        $"Lỗi khi import:\n\n{ex.Message}",
                                  "Lỗi Import"
                       );
                    StatusMessage = $"❌ Import failed: {ex.Message}";
                    System.Diagnostics.Debug.WriteLine($"Import error: {ex}");
                }
            }
            else
            {
                StatusMessage = "Import cancelled.";
            }
        }

        // ==================== Song Action Commands ====================

        /// <summary>
        /// Phát ngay một bài hát.
        /// Tích hợp với PlayerViewModel để phát nhạc.
        /// AUTO-SET QUEUE: Tự động set toàn bộ thư viện làm queue để Next/Previous hoạt động.
        /// </summary>
        private async void PlaySong(Song song)
        {
            if (song == null) return;

            try
            {
                // ✅ AUTO-SET QUEUE: Set toàn bộ FilteredSongs làm queue
                _playbackLogicService.SetQueue(FilteredSongs.ToList());

                // ✅ FIX: Set bài hát hiện tại trong queue
                if (!_playbackLogicService.SetCurrentSong(song))
                {
                    System.Diagnostics.Debug.WriteLine($"[LibraryViewModel] WARNING: Could not set current song in queue");
                }

                // Refresh player's queue view
                _playerViewModel?.RefreshQueue();

                // Gọi PlayerViewModel để load và phát bài hát
                await _playerViewModel.LoadAndPlaySongAsync(song);

                StatusMessage = $"🎵 Playing: {song.Title} - {song.Artist} (Queue: {FilteredSongs.Count} songs)";
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error playing song: {ex.Message}";
            }
        }

        /// <summary>
        /// Thêm bài hát vào hàng đợi phát tiếp theo.
        /// TODO: Tích hợp với PlaybackService khi sẵn sàng.
        /// </summary>
        private void PlayNext(Song song)
        {
            if (song == null) return;
            _playbackLogicService.InsertNext(song);

            // Refresh player's queue view so InlinePlayQueue updates immediately
            _playerViewModel?.RefreshQueue();

            StatusMessage = $"Đã thêm vào hàng đợi sau bài hiện tại: {song.Title}";
            System.Diagnostics.Debug.WriteLine($"[LibraryViewModel] PlayNext queued: {song.Title}");
        }

        /// <summary>
        /// Mở vị trí file trong Windows Explorer.
        /// </summary>
        private void OpenFileLocation(Song song)
        {
            if (song == null || string.IsNullOrEmpty(song.FilePath)) return;

            try
            {
                // Mở Windows Explorer và highlight file
                string argument = $"/select, \"{song.FilePath}\"";
                System.Diagnostics.Process.Start("explorer.exe", argument);
                StatusMessage = $"Đã mở vị trí: {song.FilePath}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Không thể mở vị trí file: {ex.Message}";
            }
        }

        /// <summary>
        /// Thêm bài hát vào playlist.
        /// Mở dialog để chọn playlist.
        /// </summary>
        private void AddToPlaylist(Song song)
        {
            if (song == null) return;

            try
            {
                var dialog = new Views.AddToPlaylistDialog(_libraryService, song)
                {
                    Owner = Application.Current.MainWindow
                };

                bool? result = dialog.ShowDialog();

                if (result == true)
                {
                    StatusMessage = $"✅ Added '{song.Title}' to playlist";

                    // ✅ FIX: Thông báo để user biết cần switch sang tab Playlist để xem
                    System.Diagnostics.Debug.WriteLine("[LibraryViewModel] Song added to playlist successfully. Switch to Playlist tab to see changes.");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error: {ex.Message}";
                Helpers.DialogHelper.ShowError(
                $"Could not add song to playlist:\n\n{ex.Message}",
           "Error"
            );
            }
        }

        /// <summary>
        /// Thêm/xóa bài hát khỏi danh sách yêu thích.
        /// Sử dụng ToggleFavoriteAsync để tự động xử lý add/remove.
        /// </summary>
        private async void AddToFavorite(Song song)
        {
            if (song == null) return;

            try
            {
                // Toggle favorite status
                bool isFavorite = await _favoriteService.ToggleFavoriteAsync(song.Id);

                // Cập nhật UI
                song.IsFavorite = isFavorite;

                // Hiển thị thông báo
                if (isFavorite)
                {
                    StatusMessage = $"❤️ Added '{song.Title}' to favorites";
                }
                else
                {
                    StatusMessage = $"💔 Removed '{song.Title}' from favorites";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error: {ex.Message}";
                Helpers.DialogHelper.ShowError(
               $"Could not update favorite status:\n\n{ex.Message}",
            "Error"
                );
            }
        }

        /// <summary>
        /// Xóa bài hát khỏi thư viện.
        /// </summary>
        private async void DeleteSong(Song song)
        {
            if (song == null) return;

            // Xác nhận trước khi xóa
            var result = MessageBox.Show(
    $"Bạn có chắc muốn xóa bài hát này?\n\n{song.Title} - {song.Artist}\n\n" +
                "⚠️ Chú ý: Bài hát sẽ bị xóa khỏi database nhưng file MP3 vẫn còn trên máy.",
    "Xác nhận xóa",
    MessageBoxButton.YesNo,
    MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                StatusMessage = $"Đang xóa '{song.Title}'...";

                // Xóa khỏi database
                await _libraryService.DeleteSongAsync(song.Id);

                // Xóa khỏi UI
                AllSongs.Remove(song);
                FilteredSongs.Remove(song);

                StatusMessage = $"✅ Đã xóa '{song.Title}'";
                System.Diagnostics.Debug.WriteLine($"[LibraryViewModel] Deleted song: {song.Title}");
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Lỗi khi xóa: {ex.Message}";
                Helpers.DialogHelper.ShowError(
          $"Không thể xóa bài hát:\n\n{ex.Message}",
               "Lỗi"
               );
            }
        }
    }
}