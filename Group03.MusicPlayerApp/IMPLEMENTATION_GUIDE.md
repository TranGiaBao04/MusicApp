# 🎵 HƯỚNG DẪN TRIỂN KHAI CHI TIẾT - MUSICPLAYERAPP

> **🚀 BẮT ĐẦU NHANH:** Xem [QUICK_START.md](QUICK_START.md) để setup trong 5 phút!  
> **📁 CẤU TRÚC THƯ MỤC:** Xem [README.md](README.md) để hiểu tổng quan kiến trúc.

## 📋 MỤC LỤC
- [Team Playbook](docs/TEAM_PLAYBOOK.md) - Vai trò & trách nhiệm từng thành viên
- [Service Contracts](docs/CONTRACTS.md) - Hợp đồng interfaces giữa các module
- [Daily Checklist](docs/DAILY_CHECKLIST.md) - Quy trình làm việc hằng ngày
1. [Giai đoạn 1: Nền tảng](#giai-đoạn-1)
2. [Giai đoạn 2: Xây dựng Logic](#giai-đoạn-2)
3. [Giai đoạn 3: Tích hợp](#giai-đoạn-3)
4. [Bổ sung thiết yếu](#bổ-sung)
5. [Đánh giá tổng quan](#đánh-giá)

---

## ✨ ĐIỂM MỚI: Khung code đã sẵn sàng!

Các file sau đã được tạo sẵn với comment chi tiết:
- ✅ `Services/Contracts/` - Tất cả interfaces
- ✅ `Services/Implementations/` - Stub classes với TODO list
- ✅ `Data/Entities/` - SongEntity, PlaylistEntity, PlayHistoryEntity
- ✅ `Data/MusicPlayerDbContext.cs` - EF Core configuration
- ✅ `Models/` - Song, Playlist với INotifyPropertyChanged
- ✅ `ViewModels/ViewModelBase.cs` - Base class cho VM
- ✅ `Helpers/` - RelayCommand, EntityModelMapper
- ✅ `Converters/` - TimeSpan converters
- ✅ `App.xaml.cs` - DI configuration

👉 **Team chỉ cần implement logic trong các file stub đã có!**

---

## 🔷 GIAI ĐOẠN 1: NỀN TẢNG (Thứ Hai - Thứ Ba)

### 👤 **THÀNH VIÊN 1 - Team Lead**

#### 📄 `Models/Song.cs`
```csharp
public class Song : INotifyPropertyChanged
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Artist { get; set; }
    public string Album { get; set; }
    public TimeSpan Duration { get; set; }
    public string FilePath { get; set; }
    public string CoverArtPath { get; set; }
    public int PlayCount { get; set; }
    public DateTime DateAdded { get; set; }
    
    // INotifyPropertyChanged implementation
}
```

#### 📄 `Models/Playlist.cs`
```csharp
public class Playlist : INotifyPropertyChanged
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ObservableCollection<Song> Songs { get; set; }
    public DateTime CreatedDate { get; set; }
    public string Description { get; set; }
}
```

#### 📄 `Services/ILibraryService.cs`
```csharp
public interface ILibraryService
{
    Task<List<Song>> ImportSongsFromFolderAsync(string folderPath);
    Task<List<Song>> GetAllSongsAsync();
    Task<List<Song>> SearchSongsAsync(string keyword);
    Task DeleteSongAsync(int songId);
    
    // Playlist management
    Task<List<Playlist>> GetAllPlaylistsAsync();
    Task<Playlist> CreatePlaylistAsync(string name);
    Task AddSongToPlaylistAsync(int playlistId, Song song);
    Task RemoveSongFromPlaylistAsync(int playlistId, int songId);
}
```

#### 📄 `Services/IPlaybackLogicService.cs`
```csharp
public interface IPlaybackLogicService
{
    Song CurrentSong { get; }
    List<Song> Queue { get; }
    
    void SetQueue(List<Song> songs);
    Song GetNextSong();
    Song GetPreviousSong();
    void Shuffle();
    void SetRepeatMode(RepeatMode mode);
}

public enum RepeatMode { None, RepeatOne, RepeatAll }
```

---

### 👤 **THÀNH VIÊN 2 - Playback Engine**

#### 📄 `Services/IAudioPlayerService.cs`
```csharp
public interface IAudioPlayerService
{
    event EventHandler<double> PositionChanged;
    event EventHandler PlaybackFinished;
    
    bool IsPlaying { get; }
    TimeSpan Duration { get; }
    TimeSpan Position { get; set; }
    float Volume { get; set; }
    
    Task LoadAsync(string filePath);
    void Play();
    void Pause();
    void Stop();
    float[] GetFFTData(); // Cho visualizer
}
```

#### 🧪 **Project thử nghiệm NAudio**
Tạo Console App riêng để test:
```csharp
using NAudio.Wave;

var audioFile = new AudioFileReader("test.mp3");
var outputDevice = new WaveOutEvent();
outputDevice.Init(audioFile);
outputDevice.Play();
Thread.Sleep(5000);
outputDevice.Stop();
```

---

### 👤 **THÀNH VIÊN 3 - Main Player UI**

#### 📄 `Views/PlayerView.xaml`
```xml
<UserControl x:Class="Group03.MusicPlayerApp.Views.PlayerView">
    <Grid>
        <!-- Album Art -->
        <Image Source="{Binding CurrentSongCoverArt}" Width="300" Height="300"/>
        
        <!-- Song Info -->
        <TextBlock Text="{Binding CurrentSongTitle}" FontSize="24"/>
        <TextBlock Text="{Binding CurrentSongArtist}" FontSize="16"/>
        
        <!-- Progress Bar -->
        <Slider Value="{Binding Position}" Maximum="{Binding Duration}"/>
        <TextBlock Text="{Binding CurrentTime}"/>
        <TextBlock Text="{Binding TotalTime}"/>
        
        <!-- Controls -->
        <Button Command="{Binding PlayPauseCommand}" Content="▶️"/>
        <Button Command="{Binding PreviousCommand}" Content="⏮️"/>
        <Button Command="{Binding NextCommand}" Content="⏭️"/>
        <Button Command="{Binding ShuffleCommand}" Content="🔀"/>
        
        <!-- Volume -->
        <Slider Value="{Binding Volume}" Maximum="100"/>
    </Grid>
</UserControl>
```

#### 📄 `ViewModels/PlayerViewModel.cs` (với Mock)
```csharp
public class PlayerViewModel : ViewModelBase
{
    private readonly IAudioPlayerService _audioPlayer;
    
    public ICommand PlayPauseCommand { get; }
    public ICommand NextCommand { get; }
    public ICommand PreviousCommand { get; }
    
    public PlayerViewModel()
    {
        // Mock service cho giai đoạn 1
        _audioPlayer = new MockAudioPlayerService();
        
        PlayPauseCommand = new RelayCommand(ExecutePlayPause);
    }
    
    private void ExecutePlayPause()
    {
        if (_audioPlayer.IsPlaying)
            _audioPlayer.Pause();
        else
            _audioPlayer.Play();
    }
}
```

---

### 👤 **THÀNH VIÊN 4 - Library UI**

#### 📄 `Views/LibraryView.xaml`
```xml
<UserControl x:Class="Group03.MusicPlayerApp.Views.LibraryView">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>
        
        <!-- Toolbar -->
        <StackPanel Grid.Row="0" Orientation="Horizontal">
            <Button Command="{Binding ImportFolderCommand}" Content="📂 Import Folder"/>
            <TextBox Text="{Binding SearchText, UpdateSourceTrigger=PropertyChanged}" 
                     Width="200" PlaceholderText="Search..."/>
            <Button Command="{Binding CreatePlaylistCommand}" Content="➕ New Playlist"/>
        </StackPanel>
        
        <!-- Song List -->
        <ListView Grid.Row="1" ItemsSource="{Binding Songs}" 
                  SelectedItem="{Binding SelectedSong}">
            <ListView.View>
                <GridView>
                    <GridViewColumn Header="Title" DisplayMemberBinding="{Binding Title}"/>
                    <GridViewColumn Header="Artist" DisplayMemberBinding="{Binding Artist}"/>
                    <GridViewColumn Header="Duration" DisplayMemberBinding="{Binding Duration}"/>
                </GridView>
            </ListView.View>
        </ListView>
    </Grid>
</UserControl>
```

#### 📄 `ViewModels/LibraryViewModel.cs` (với Mock)
```csharp
public class LibraryViewModel : ViewModelBase
{
    private readonly ILibraryService _libraryService;
    public ObservableCollection<Song> Songs { get; set; }
    
    public ICommand ImportFolderCommand { get; }
    public ICommand CreatePlaylistCommand { get; }
    
    public LibraryViewModel()
    {
        _libraryService = new MockLibraryService();
        Songs = new ObservableCollection<Song>();
        
        ImportFolderCommand = new RelayCommand(ExecuteImportFolder);
    }
    
    private async void ExecuteImportFolder()
    {
        // Mock data
        var mockSongs = await _libraryService.GetAllSongsAsync();
        Songs.Clear();
        foreach (var song in mockSongs)
            Songs.Add(song);
    }
}
```

---

### 👤 **THÀNH VIÊN 5 - Visualizer**

#### 📄 `Views/VisualizerView.xaml`
```xml
<UserControl x:Class="Group03.MusicPlayerApp.Views.VisualizerView">
    <ItemsControl ItemsSource="{Binding BarHeights}">
        <ItemsControl.ItemsPanel>
            <ItemsPanelTemplate>
                <StackPanel Orientation="Horizontal"/>
            </ItemsPanelTemplate>
        </ItemsControl.ItemsPanel>
        <ItemsControl.ItemTemplate>
            <DataTemplate>
                <Rectangle Width="5" Height="{Binding}" Fill="Cyan" Margin="2"/>
            </DataTemplate>
        </ItemsControl.ItemTemplate>
    </ItemsControl>
</UserControl>
```

#### 📄 `ViewModels/VisualizerViewModel.cs`
```csharp
public class VisualizerViewModel : ViewModelBase
{
    public ObservableCollection<int> BarHeights { get; set; }
    private DispatcherTimer _timer;
    
    public VisualizerViewModel()
    {
        BarHeights = new ObservableCollection<int>();
        for (int i = 0; i < 50; i++)
            BarHeights.Add(0);
        
        // Mock animation
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _timer.Tick += (s, e) => UpdateBars();
        _timer.Start();
    }
    
    private void UpdateBars()
    {
        var random = new Random();
        for (int i = 0; i < BarHeights.Count; i++)
            BarHeights[i] = random.Next(10, 100);
    }
}
```

---

### 👤 **THÀNH VIÊN 6 - Data Engineer**

#### 📄 `Data/MusicPlayerDbContext.cs`
```csharp
public class MusicPlayerDbContext : DbContext
{
    public DbSet<SongEntity> Songs { get; set; }
    public DbSet<PlayHistoryEntity> PlayHistory { get; set; }
    public DbSet<PlaylistEntity> Playlists { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    // Ưu tiên dùng biến môi trường MUSICPLAYERAPP_CONNECTION_STRING nếu có, fallback LocalDB
    // Ví dụ đặt biến (PowerShell):
    //   $env:MUSICPLAYERAPP_CONNECTION_STRING = "Server=.\\SQLEXPRESS;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True"
    //   # hoặc dùng SQL Auth
    //   $env:MUSICPLAYERAPP_CONNECTION_STRING = "Server=yourServer;Database=MusicPlayerDb;User Id=sa;Password=yourPwd;TrustServerCertificate=True"
    // Xoá biến để dùng LocalDB: Remove-Item Env:\MUSICPLAYERAPP_CONNECTION_STRING
    optionsBuilder.UseSqlServer(connectionString);
    }
}
```

#### 📄 `Data/Entities.cs`
```csharp
public class SongEntity
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Artist { get; set; }
    public string FilePath { get; set; }
    public long DurationTicks { get; set; }
    public int PlayCount { get; set; }
}

public class PlayHistoryEntity
{
    public int Id { get; set; }
    public int SongId { get; set; }
    public DateTime PlayedAt { get; set; }
    public int ListenDuration { get; set; }
}
```

#### 📄 `Services/IAnalyticsService.cs`
```csharp
public interface IAnalyticsService
{
    Task LogPlayHistoryAsync(int songId);
    Task<List<Song>> GetMostPlayedSongsAsync(int count = 10);
    Task<List<Song>> GetRecentlyPlayedAsync(int count = 10);
    Task<Dictionary<string, int>> GetTopArtistsAsync(int count = 5);
}
```

---

## 🔷 GIAI ĐOẠN 2: XÂY DỰNG LOGIC (Thứ Tư - Thứ Năm)

### 👤 **THÀNH VIÊN 1**

#### 📄 `Services/LibraryService.cs`
```csharp
public class LibraryService : ILibraryService
{
    private readonly MusicPlayerDbContext _dbContext;
    
    public async Task<List<Song>> ImportSongsFromFolderAsync(string folderPath)
    {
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
                    Artist = tagFile.Tag.FirstPerformer ?? "Unknown",
                    Album = tagFile.Tag.Album ?? "Unknown",
                    Duration = tagFile.Properties.Duration,
                    FilePath = file,
                    DateAdded = DateTime.Now
                };
                
                // Save to database
                var entity = MapToEntity(song);
                _dbContext.Songs.Add(entity);
                songs.Add(song);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error importing {file}: {ex.Message}");
            }
        }
        
        await _dbContext.SaveChangesAsync();
        return songs;
    }
    
    public async Task<List<Song>> SearchSongsAsync(string keyword)
    {
        var entities = await _dbContext.Songs
            .Where(s => s.Title.Contains(keyword) || s.Artist.Contains(keyword))
            .ToListAsync();
        return entities.Select(MapToModel).ToList();
    }
}
```

---

### 👤 **THÀNH VIÊN 2**

#### 📄 `Services/AudioPlayerService.cs`
```csharp
public class AudioPlayerService : IAudioPlayerService
{
    private AudioFileReader _audioFile;
    private WaveOutEvent _outputDevice;
    private DispatcherTimer _positionTimer;
    
    public event EventHandler<double> PositionChanged;
    public event EventHandler PlaybackFinished;
    
    public bool IsPlaying => _outputDevice?.PlaybackState == PlaybackState.Playing;
    public TimeSpan Duration => _audioFile?.TotalTime ?? TimeSpan.Zero;
    
    public async Task LoadAsync(string filePath)
    {
        Stop();
        _audioFile = new AudioFileReader(filePath);
        _outputDevice = new WaveOutEvent();
        _outputDevice.Init(_audioFile);
        _outputDevice.PlaybackStopped += OnPlaybackStopped;
        
        StartPositionTimer();
    }
    
    public void Play()
    {
        _outputDevice?.Play();
    }
    
    public void Pause()
    {
        _outputDevice?.Pause();
    }
    
    private void StartPositionTimer()
    {
        _positionTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _positionTimer.Tick += (s, e) => 
        {
            if (_audioFile != null)
                PositionChanged?.Invoke(this, _audioFile.CurrentTime.TotalSeconds);
        };
        _positionTimer.Start();
    }
    
    public float[] GetFFTData()
    {
        // Implement FFT for visualizer
        var fftBuffer = new float[1024];
        // ... NAudio FFT processing
        return fftBuffer;
    }
}
```

---

### 👤 **THÀNH VIÊN 6**

#### 📄 `Services/AnalyticsService.cs`
```csharp
public class AnalyticsService : IAnalyticsService
{
    private readonly MusicPlayerDbContext _dbContext;
    
    public async Task LogPlayHistoryAsync(int songId)
    {
        var history = new PlayHistoryEntity
        {
            SongId = songId,
            PlayedAt = DateTime.Now
        };
        _dbContext.PlayHistory.Add(history);
        
        // Increment play count
        var song = await _dbContext.Songs.FindAsync(songId);
        if (song != null)
            song.PlayCount++;
        
        await _dbContext.SaveChangesAsync();
    }
    
    public async Task<List<Song>> GetMostPlayedSongsAsync(int count = 10)
    {
        var songs = await _dbContext.Songs
            .OrderByDescending(s => s.PlayCount)
            .Take(count)
            .ToListAsync();
        return songs.Select(MapToModel).ToList();
    }
}
```

---

## 🔷 GIAI ĐOẠN 3: TÍCH HỢP (Thứ Sáu - Cuối tuần)

### 📄 `App.xaml.cs` - Dependency Injection
```csharp
public partial class App : Application
{
    private ServiceProvider _serviceProvider;
    
    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        
        // Register DbContext
        services.AddDbContext<MusicPlayerDbContext>();
        
        // Register Services
        services.AddSingleton<IAudioPlayerService, AudioPlayerService>();
        services.AddSingleton<ILibraryService, LibraryService>();
        services.AddSingleton<IPlaybackLogicService, PlaybackLogicService>();
        services.AddSingleton<IAnalyticsService, AnalyticsService>();
        
        // Register ViewModels
        services.AddTransient<PlayerViewModel>();
        services.AddTransient<LibraryViewModel>();
        services.AddTransient<VisualizerViewModel>();
        
        // Register MainWindow
        services.AddSingleton<MainWindow>();
        
        _serviceProvider = services.BuildServiceProvider();
        
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}
```

---

## ⚠️ BỔ SUNG THIẾT YẾU (Chưa có trong plan)

### 1️⃣ **Helpers/RelayCommand.cs**
```csharp
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool> _canExecute;
    
    public RelayCommand(Action execute, Func<bool> canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }
    
    public event EventHandler CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }
    
    public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;
    public void Execute(object parameter) => _execute();
}
```

### 2️⃣ **ViewModels/ViewModelBase.cs**
```csharp
public class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
    protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
            return false;
        
        storage = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
```

### 3️⃣ **MainWindow.xaml** - Layout chính
```xml
<Window x:Class="Group03.MusicPlayerApp.Views.MainWindow">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="*"/>
            <RowDefinition Height="200"/>
        </Grid.RowDefinitions>
        
        <!-- Top: Library + Visualizer -->
        <Grid Grid.Row="0">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="2*"/>
                <ColumnDefinition Width="*"/>
            </Grid.ColumnDefinitions>
            
            <views:LibraryView Grid.Column="0"/>
            <views:VisualizerView Grid.Column="1"/>
        </Grid>
        
        <!-- Bottom: Player -->
        <views:PlayerView Grid.Row="1"/>
    </Grid>
</Window>
```

### 4️⃣ **NuGet Packages cần cài**
```xml
<PackageReference Include="NAudio" Version="2.2.1" />
<PackageReference Include="TagLibSharp" Version="2.3.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
<!-- Using SQL Server provider in this project -->
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.10" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="9.0.0" />
```

---

## 📊 ĐÁNH GIÁ TỔNG QUAN

### ✅ **NHỮNG GÌ ĐÃ ĐỦ:**
- ✔️ Kiến trúc MVVM hoàn chỉnh
- ✔️ Phân công 6 người hợp lý
- ✔️ Chức năng cốt lõi đầy đủ (Play, Library, Playlist)
- ✔️ Database với EF Core
- ✔️ Visualizer sóng nhạc
- ✔️ Analytics và thống kê

### ⚠️ **CÒN THIẾU (Cần bổ sung):**
1. **UI/UX Theme** - Cần thiết kế theme đẹp (Material, Fluent, hoặc Modern)
2. **Icon Pack** - Cần icons đẹp cho buttons
3. **Error Handling** - Cần xử lý lỗi toàn diện
4. **Settings View** - Cài đặt theme, ngôn ngữ
5. **Context Menu** - Right-click menu cho songs
6. **Drag & Drop** - Kéo thả file vào app
7. **Keyboard Shortcuts** - Space = Play/Pause, etc.
8. **Cover Art Extraction** - Lấy ảnh bìa từ MP3
9. **Equalizer** - EQ đơn giản (Bass, Treble)
10. **Export Playlist** - Xuất playlist ra file M3U

### 🎨 **ĐỂ GIAO DIỆN ĐẸP:**
- Sử dụng **MaterialDesignInXamlToolkit** hoặc **ModernWpf**
- Gradients, shadows, animations
- Dark mode / Light mode
- Responsive layout

### 📈 **KẾT LUẬN:**
**CÓ ĐỦ** để ra sản phẩm **70-80%** chức năng.  
Để đạt **90-99%** và **giao diện đẹp**, cần:
- Thêm 2-3 ngày polish UI
- Implement 5 features bổ sung trên
- Testing kỹ lưỡng

**Khuyến nghị:** Follow plan hiện tại, sau đó dành 1-2 ngày cuối để:
1. Áp dụng Material Design theme
2. Thêm animations
3. Fix bugs
4. Polish UX

---

## 📞 LIÊN HỆ & HỖ TRỢ
Nếu gặp khó khăn ở bước nào, hãy hỏi ngay!

---

## 🧭 MAPPING YÊU CẦU ĐỀ TÀI → PLAN

Yêu cầu của thầy | Tình trạng trong plan | Ghi chú triển khai
:--|:--:|:--
App chơi nhạc (hoặc video) | ĐÃ CÓ (Music) | Audio qua NAudio. Nếu muốn thêm Video: xem mục “Scope video (tùy chọn)” bên dưới.
Playlist | ĐÃ CÓ | Model `Playlist`, `ILibraryService` và UI LibraryView.
Import file nhạc | ĐÃ CÓ | `LibraryService.ImportSongsFromFolderAsync` + TagLib#.
Mô tả thông tin nhạc | ĐÃ CÓ | Lấy metadata (Title/Artist/Album/Duration/Cover) bằng TagLib#.
Chế độ chơi (tuần tự, shuffle, repeat) | ĐÃ CÓ | `IPlaybackLogicService` với `RepeatMode`, `Shuffle()`.
Visualizer (không bắt buộc) | ĐÃ CÓ | `VisualizerView` + FFT từ NAudio.
Lưu lịch sử/Thống kê (không bắt buộc) | ĐÃ CÓ | `AnalyticsService` + EF Core SQL Server.

Kết luận: Plan hiện tại đáp ứng đúng scope đề tài “app nghe nhạc + playlist + import + metadata + chế độ phát”. Đủ để demo đạt yêu cầu, còn video là tùy chọn.

### 📼 Scope video (tùy chọn)
- Nếu muốn hỗ trợ video nhanh: tạo `IVideoPlayerService` + `VideoPlayerService` dùng `MediaElement` (WPF) cho MP4/H.264; UI đơn giản: chọn file → Play/Pause/Seek.
- Không ảnh hưởng tới audio; làm theo nhánh phụ, tích hợp ở Giai đoạn 3 nếu còn thời gian.

---

## ✅ CHECKLIST DEMO/ACCEPTANCE (15–20 phút)

1) Import thư mục nhạc → hiện danh sách Title/Artist/Duration (3–5s mỗi thao tác)  
2) Double-click bài hát → Player hiển thị thông tin, phát nhạc, thanh thời gian chạy  
3) Nút Play/Pause/Next/Prev hoạt động, Volume kéo được  
4) Chuyển chế độ: Sequential ↔ Shuffle ↔ Repeat (hiển thị trạng thái)  
5) Tạo playlist mới, Add/Remove bài, phát từ playlist  
6) Tìm kiếm theo từ khóa (Title/Artist)  
7) Visualizer hiển thị (mock hoặc thật từ FFT)  
8) Đóng/mở app → dữ liệu thư viện/playlist vẫn còn (SQL Server LocalDB mặc định)  

Bonus (nếu có): Hiển thị ảnh bìa; Thống kê Top Played; Dark/Light theme.

---

## ⏱️ TIMELINE 1 TUẦN – KHẢ THI KHÔNG?

- GĐ1 (T2–T3): Khả thi nếu mỗi người hoàn thành interface + mock và đẩy code sớm.  
- GĐ2 (T4–T5): Cần khoá scope, không mở rộng tính năng. Ưu tiên: Import/Play/Playlist/Shuffle/Repeat.  
- GĐ3 (T6–CN): Dành ít nhất nửa ngày cho tích hợp + nửa ngày test + nửa ngày polish UI (Material/Modern).  

Rủi ro chính và cách xử lý:
- NAudio/TagLib lỗi môi trường: chuẩn bị console test nhỏ; commit sample code chạy được.  
- Trễ UI: dùng theme sẵn (MaterialDesignInXamlToolkit) thay vì tự style từ đầu.  
- Merge conflict: mỗi người 1 nhánh theo module, PR sớm mỗi ngày.  

---

## 🎨 BỔ SUNG TỐI THIỂU ĐỂ “ĐẸP VỪA ĐỦ”

- Thêm theme: MaterialDesignInXamlToolkit; đặt BaseTheme=Dark, Primary=DeepPurple.  
- Icon nút: dùng Segoe Fluent Icons hoặc `MaterialDesignPackIcon`.  
- Trạng thái phát: hiển thị rõ Shuffle/Repeat đang bật.  
- Bắt lỗi thân thiện: toast/snackbar khi import thất bại.  

---

## 📌 TIÊU CHÍ DONE

- Build và chạy trên máy demo không lỗi.  
- Import → Phát → Điều khiển → Playlist → Tìm kiếm hoạt động mượt.  
- UI thống nhất theme, icon rõ ràng, layout không vỡ ở 1366×768.  
- Dữ liệu lưu được (SQL Server/LocalDB) và mở lại vẫn còn.  

---

## 🧩 KIẾN TRÚC: 3-LAYER + MVVM (Giải thích & Đối chiếu Plan)

Tầng/layer | Thư mục hiện tại | Vai trò | Thành phần trong plan/code
:--|:--|:--|:--
Presentation (UI) | `Views/`, `ViewModels/` | XAML + VM, binding, command | `PlayerView`, `LibraryView`, `VisualizerView` + `PlayerViewModel`, `LibraryViewModel`, `VisualizerViewModel`
Application/Domain (Business) | `Services/` | Nghiệp vụ phát nhạc, hàng đợi, thư viện, thống kê | `IAudioPlayerService`, `AudioPlayerService`, `IPlaybackLogicService`, `ILibraryService`, `IAnalyticsService`
Data (Persistence) | `Data/` | Lưu trữ, truy vấn, migration | `MusicPlayerDbContext`, `SongEntity`, `PlayHistoryEntity`, `PlaylistEntity`
Shared/Utils | `Helpers/` | RelayCommand, mapper, tiện ích | `RelayCommand`, (đề xuất) `EntityModelMapper`

Luồng dữ liệu: View ↔ ViewModel ⇄ Services (Application) ⇄ DbContext (Data).  
Plan đang bám đúng mô hình: UI dùng MOCK ở GĐ1, thay bằng Service thật ở GĐ3 qua DI.

---

## ✅ SRP (Single Responsibility Principle) – Kiểm tra nhanh

- `Song` (Model) và `SongEntity` (Entity) tách riêng: ĐÚNG SRP. Khuyến nghị thêm mapper để tránh rối code trong service.  
- `LibraryService`: chỉ nên làm 2 việc chính: (1) import/đọc metadata, (2) quản lý library/playlist thông qua DbContext. Nếu dài, tách `PlaylistService` riêng.  
- `AudioPlayerService`: chỉ phụ trách device-level playback (Load/Play/Pause/Seek/FFT). Logic hàng đợi/Shuffle/Repeat đặt ở `PlaybackLogicService`: ĐÚNG SRP.  
- `AnalyticsService`: chỉ log và truy vấn thống kê: ĐÚNG SRP.  
- `ViewModel`s: không truy cập DbContext trực tiếp; chỉ gọi interface services: ĐÚNG SRP.  

Thiếu nhỏ (đề xuất):
- Thêm `Helpers/EntityModelMapper.cs` (hoặc `Mapping/`) để map Entity ↔ Model.  
- Chia `Services/` thành `Services/Contracts` (interfaces) và `Services/Implementations` (classes) để rõ ràng hơn.

---

## 🧑‍🤝‍🧑 Phân bổ công việc – Có đều cho 6 thành viên?

Tổng quan: Khá cân bằng. Một số tinh chỉnh để công bằng/đỡ nghẽn:
- TV1 (Lead): Ngày 1-2 làm models + interfaces + skeleton DI; Ngày 3-4 làm `LibraryService`; bắt cặp TV6 cho mapping/migration.  
- TV2 (Playback): Chuẩn bị MOCK đơn giản cho UI sớm (GĐ1), sau đó tích hợp NAudio và sự kiện (GĐ2).  
- TV3 (Player UI) & TV4 (Library UI): workload nặng về XAML. Cho sớm assets/icon và control template; chia rõ phần.  
- TV5 (Visualizer): Nếu FFT thật trễ, demo bằng mock trước (đã có), sau đó nối sang `IAudioPlayerService.GetFFTData()`.  
- TV6 (Data): Chịu trách nhiệm migration + seeding + query thống kê; phối hợp TV1 về import mapping (ticks ↔ TimeSpan).  

---

## 🗂️ Cần làm gì với cấu trúc thư mục hiện tại (hành động cụ thể)

1) Chuẩn hóa folder 3-layer + MVVM:
    - `Services/Contracts/` → chứa: `IAudioPlayerService.cs`, `ILibraryService.cs`, `IPlaybackLogicService.cs`, `IAnalyticsService.cs`.
    - `Services/Implementations/` → `AudioPlayerService.cs`, `LibraryService.cs`, `PlaybackLogicService.cs`, `AnalyticsService.cs`.
    - `Data/Entities/` → `SongEntity.cs`, `PlaylistEntity.cs`, `PlayHistoryEntity.cs`; `Data/Migrations/` sẽ do EF tạo.
    - `Helpers/` → `RelayCommand.cs`, `EntityModelMapper.cs` (đề xuất), tiện ích chung.
    - `Resources/` (đề xuất) → Theme, Styles, Icons.

2) Thêm mapper (đề xuất tối giản):
    - `Helpers/EntityModelMapper.cs`: `Song ToModel(SongEntity e)`, `SongEntity ToEntity(Song m)`; tránh lặp map trong Services.

3) Cấu hình DI trong `App.xaml.cs`:
    - Đăng ký interfaces → implementations theo scope hợp lý: `AddSingleton` cho services stateless/long-lived (player, logic), `AddDbContext` cho EF.

4) EF Core:
    - Dùng SQL Server (mặc định LocalDB); chạy migration sớm để ổn định schema.  
    - Lưu ý `DurationTicks` ↔ `TimeSpan` khi map.

5) UI/Binding:
    - Bảo đảm tất cả `ICommand` dùng `RelayCommand`/`RelayCommand<T>`.  
    - Không code-behind xử lý nghiệp vụ; mọi logic qua ViewModel + Service.  
    - Xác định DataContext bằng DI hoặc ViewModelLocator.

6) Video (tùy chọn):
    - Nếu thêm: tạo `Services/Contracts/IVideoPlayerService.cs` + `Services/Implementations/VideoPlayerService.cs` (WPF `MediaElement`).  
    - Tạo `Views/VideoPlayerView.xaml` + `ViewModels/VideoPlayerViewModel.cs`; route tối giản.

---

## 🔎 Sai lệch/Điểm cần lưu ý nhỏ

- Code snippet `MainWindow.xaml` trong guide có dùng `views:` prefix; khi tích hợp thật cần khai báo xmlns trỏ đúng namespace `Group03.MusicPlayerApp.Views`.  
- `PlayerView` slider thời gian: binding `Value`/`Maximum` cần chuyển đổi `TimeSpan` ↔ double (giây); đề xuất tạo `TimeSpanToSecondsConverter`.  
- `IAudioPlayerService.Position` kiểu `TimeSpan` nhưng sự kiện `PositionChanged` đang là `double` giây; nên thống nhất một kiểu (TimeSpan) hoặc cung cấp cả hai qua converter.  
- Thêm `Stop()`/`Dispose()` xử lý giải phóng `WaveOutEvent` để tránh leak khi load bài mới.  
- Bắt lỗi I/O khi import: bỏ qua file hỏng, log gọn, show snackbar.
