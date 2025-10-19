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

        // Constructor này nhận ViewModel từ DI (App.xaml.cs)
        public MainWindow(LibraryViewModel libraryViewModel)
        {
            InitializeComponent();

            _libraryViewModel = libraryViewModel;

            // Gán DataContext (Lỗi CS0103 'LibraryViewControl' sẽ hết)
            LibraryViewControl.DataContext = _libraryViewModel;

            // Populate Recently Played list (lấy 6 bài hát đầu từ mock data)
            PopulateRecentlyPlayed();

            this.Loaded += MainWindow_Loaded;
        }

        // Hàm này gọi LoadAllSongsCommand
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