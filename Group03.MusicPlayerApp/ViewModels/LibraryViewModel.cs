using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Group03.MusicPlayerApp.Helpers;      
using Group03.MusicPlayerApp.Models;       
using Group03.MusicPlayerApp.Services.Contracts; 
using Microsoft.Win32;                     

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
        private readonly PlayerViewModel _playerViewModel;
        private ObservableCollection<Song> _allSongs;
        private ObservableCollection<Song> _filteredSongs;
        private string _statusMessage;
        private string _searchText;
        private string _currentSortBy = "Title"; // Default sort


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

        // ==================== Constructor ====================

        /// <summary>
        /// Constructor này sẽ được Dependency Injection (trong App.xaml.cs) tự động gọi
        /// và "bơm" ILibraryService và PlayerViewModel vào.
        /// </summary>
        public LibraryViewModel(ILibraryService libraryService, PlayerViewModel playerViewModel)
        {
            _libraryService = libraryService;
            _playerViewModel = playerViewModel;

            // Khởi tạo
            AllSongs = new ObservableCollection<Song>();
            FilteredSongs = new ObservableCollection<Song>();
            SearchText = string.Empty;
            StatusMessage = "Khởi tạo...";

            // ==================== MOCK DATA cho testing UI ====================
            // TODO: Xóa phần này khi đã test xong UI
            LoadMockData();
            // ==================================================================

            // Khởi tạo các Commands
            // Dùng AsyncRelayCommand mà chúng ta đã tạo trong Helpers
            ImportFolderCommand = new AsyncRelayCommand(ImportFolderAsync);
            LoadAllSongsCommand = new AsyncRelayCommand(LoadAllSongsAsync);

            // Commands cho các hành động trên bài hát
            PlaySongCommand = new RelayCommand<Song>(PlaySong);
            PlayNextCommand = new RelayCommand<Song>(PlayNext);
            OpenFileLocationCommand = new RelayCommand<Song>(OpenFileLocation);

            // Command cho sắp xếp
            SortCommand = new RelayCommand<string>(SortBy);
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
                var searchLower = SearchText.ToLower();
                filteredList = AllSongs.Where(song =>
                    song.Title?.ToLower().Contains(searchLower) == true ||
                    song.Artist?.ToLower().Contains(searchLower) == true ||
                    song.Album?.ToLower().Contains(searchLower) == true);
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
                StatusMessage = "Đang import, vui lòng chờ... (có thể mất vài phút)";

                try
                {
                    // Gọi service của Thành viên 1 để quét thư mục và lưu vào DB
                    var importedSongs = await _libraryService.ImportSongsFromFolderAsync(folderPath);

                    // Sau khi import xong, chúng ta tải LẠI toàn bộ danh sách từ DB
                    // để đảm bảo UI được cập nhật
                    await LoadAllSongsAsync();

                    StatusMessage = $"Import thành công! Đã thêm {importedSongs.Count} bài hát mới.";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Lỗi khi import thư mục: {ex.Message}";
                }
            }
            else
            {
                StatusMessage = "Đã hủy thao tác import.";
            }
        }

        // ==================== Song Action Commands ====================

        /// <summary>
        /// Phát ngay một bài hát.
        /// Tích hợp với PlayerViewModel để phát nhạc.
        /// </summary>
        private async void PlaySong(Song song)
        {
            if (song == null) return;

            try
            {
                // Gọi PlayerViewModel để load và phát bài hát
                await _playerViewModel.LoadAndPlaySongAsync(song);
                StatusMessage = $"Đang phát: {song.Title} - {song.Artist}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi khi phát bài hát: {ex.Message}";
            }
        }

        /// <summary>
        /// Thêm bài hát vào hàng đợi phát tiếp theo.
        /// TODO: Tích hợp với PlaybackService khi sẵn sàng.
        /// </summary>
        private void PlayNext(Song song)
        {
            if (song == null) return;

            // TODO: Gọi PlaybackService để thêm vào queue
            StatusMessage = $"Đã thêm vào hàng đợi: {song.Title}";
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
    }
}