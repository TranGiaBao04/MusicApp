// Trong file: Views/MainWindow.xaml.cs
using System.Windows;
using System.Collections.Generic;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Views
{
    public partial class MainWindow : Window
    {
        private readonly LibraryViewModel _libraryViewModel;
        private readonly PlayerViewModel _playerViewModel;

        // Constructor nhận cả LibraryViewModel và PlayerViewModel từ DI
        public MainWindow(LibraryViewModel libraryViewModel, PlayerViewModel playerViewModel)
        {
            InitializeComponent();

            _libraryViewModel = libraryViewModel;
            _playerViewModel = playerViewModel;

            // Gán DataContext cho LibraryView
            LibraryViewControl.DataContext = _libraryViewModel;
            
            // Gán DataContext cho PlayerView
            PlayerViewControl.DataContext = _playerViewModel;

            // Populate Recently Played list (lấy 6 bài hát đầu từ mock data)
            PopulateRecentlyPlayed();

            // ==================== TEST MODE: KHÔNG CẦN DATABASE ====================
            // Comment out phần này để dùng mock data thay vì load từ DB
            // this.Loaded += MainWindow_Loaded;
            // =======================================================================
        }

        // Hàm này gọi LoadAllSongsCommand (ĐANG COMMENT OUT)
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (_libraryViewModel.LoadAllSongsCommand.CanExecute(null))
            {
                // Gọi hàm ExecuteAsync mà chúng ta đã sửa
                await ((AsyncRelayCommand)_libraryViewModel.LoadAllSongsCommand).ExecuteAsync(null);

                // Cập nhật lại Recently Played list sau khi load xong
                PopulateRecentlyPlayed();
            }
        }

        private void PopulateRecentlyPlayed()
        {
            // Lấy 6 bài hát đầu tiên từ FilteredSongs để hiển thị trong Recently Played
            var recentSongs = new List<Song>();
            int count = 0;
            foreach (var song in _libraryViewModel.FilteredSongs)
            {
                if (count >= 6) break;
                recentSongs.Add(song);
                count++;
            }
            RecentlyPlayedList.ItemsSource = recentSongs;
        }
    }
}