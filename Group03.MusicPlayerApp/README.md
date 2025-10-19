# 🎵 MusicPlayerApp - Cấu trúc thư mục & Hướng dẫn

## 📁 Cấu trúc thư mục (3-Layer + MVVM)

```
Group03.MusicPlayerApp/
│
├── 📂 Models/                      # UI Models (có INotifyPropertyChanged)
│   ├── Song.cs                     # Model bài hát
│   └── Playlist.cs                 # Model playlist
│
├── 📂 Views/                       # XAML UI
│   ├── MainWindow.xaml             # Cửa sổ chính
│   ├── PlayerView.xaml             # UI player (TV3)
│   ├── LibraryView.xaml            # UI thư viện (TV4)
│   └── VisualizerView.xaml         # UI visualizer (TV5)
│
├── 📂 ViewModels/                  # ViewModels (MVVM pattern)
│   ├── ViewModelBase.cs            # Base class cho tất cả VM
│   ├── PlayerViewModel.cs          # VM cho PlayerView (TV3)
│   ├── LibraryViewModel.cs         # VM cho LibraryView (TV4)
│   └── VisualizerViewModel.cs      # VM cho VisualizerView (TV5)
│
├── 📂 Services/                    # Business Logic Layer
│   ├── 📂 Contracts/               # Interfaces (hợp đồng giữa các thành viên)
│   │   ├── IAudioPlayerService.cs      # TV2: Playback engine
│   │   ├── ILibraryService.cs          # TV1: Quản lý thư viện
│   │   ├── IPlaybackLogicService.cs    # TV1/2: Logic hàng đợi
│   │   └── IAnalyticsService.cs        # TV6: Thống kê
│   │
│   └── 📂 Implementations/         # Concrete classes
│       ├── AudioPlayerService.cs       # NAudio integration
│       ├── LibraryService.cs           # Import/search với TagLib
│       ├── PlaybackLogicService.cs     # Shuffle/Repeat logic
│       └── AnalyticsService.cs         # Query thống kê
│
├── 📂 Data/                        # Data Access Layer (EF Core)
│   ├── 📂 Entities/                # Database entities
│   │   ├── SongEntity.cs               # Entity cho bảng Songs
│   │   ├── PlayHistoryEntity.cs        # Entity cho bảng PlayHistory
│   │   └── PlaylistEntity.cs           # Entity cho bảng Playlists
│   │
│   ├── MusicPlayerDbContext.cs     # EF Core DbContext (SQL Server)
│   └── 📂 Migrations/              # EF migrations (tự động tạo)
│
├── 📂 Helpers/                     # Utilities & Helpers
│   ├── RelayCommand.cs             # ICommand implementation
│   └── EntityModelMapper.cs        # Map Entity ↔ Model
│
├── 📂 Converters/                  # XAML Value Converters
│   ├── TimeSpanToSecondsConverter.cs   # TimeSpan ↔ double
│   └── TimeSpanToStringConverter.cs    # TimeSpan → "mm:ss"
│
├── 📂 Resources/                   # Themes, Styles, Icons
│   └── (sẽ thêm sau)
│
├── 📂 docs/                        # Tài liệu team
│   ├── TEAM_PLAYBOOK.md            # Vai trò & trách nhiệm
│   ├── CONTRACTS.md                # Hợp đồng interfaces
│   └── DAILY_CHECKLIST.md          # Quy trình hằng ngày
│
├── App.xaml.cs                     # Entry point + DI configuration
└── IMPLEMENTATION_GUIDE.md         # Hướng dẫn triển khai chi tiết
```

---

## 🎯 Luồng dữ liệu (Data Flow)

```
User Interaction (View)
    ↕ Binding
ViewModel (Commands, Properties)
    ↕ Method calls
Services (Business Logic)
    ↕ LINQ queries
DbContext (EF Core)
    ↕ SQL
SQL Server Database (LocalDB: MusicPlayerDb)
```

---

## 🔧 NuGet Packages cần cài

```powershell
# Audio playback
Install-Package NAudio

# Metadata extraction
Install-Package TagLibSharp

# Database (EF Core + SQL Server)
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools

# Dependency Injection
Install-Package Microsoft.Extensions.DependencyInjection

# UI Theme (optional - cài sau)
Install-Package MaterialDesignThemes
Install-Package MaterialDesignColors
```

---

## 🚀 Các bước setup ban đầu

### 1. Clone repo và restore packages
```powershell
git pull origin main
dotnet restore
```

### 2. Tạo database (chỉ cần chạy 1 lần)
```powershell
# Mở Package Manager Console trong Visual Studio
Add-Migration InitialCreate
Update-Database
```

Mặc định app dùng SQL Server LocalDB với connection string:

```
Server=(localdb)\\MSSQLLocalDB;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True
```

Nếu dùng SQL Server Express/Standard:

```
Server=.\\SQLEXPRESS;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True
```

Hoặc cấu hình bằng biến môi trường (khuyến nghị khi làm việc nhóm/đổi môi trường):

```powershell
# PowerShell - áp dụng trong phiên làm việc hiện tại
$env:MUSICPLAYERAPP_CONNECTION_STRING = "Server=yourServer;Database=MusicPlayerDb;User Id=sa;Password=yourStrong(!)Password;TrustServerCertificate=True"

# Xoá để quay về LocalDB mặc định
Remove-Item Env:\MUSICPLAYERAPP_CONNECTION_STRING
```

### 3. Chạy ứng dụng
```powershell
dotnet run
# Hoặc: F5 trong Visual Studio
```

---

## 📝 Quy ước code (Code Conventions)

### Naming
- **Classes**: PascalCase (`AudioPlayerService`)
- **Interfaces**: I + PascalCase (`IAudioPlayerService`)
- **Methods**: PascalCase (`GetAllSongsAsync`)
- **Properties**: PascalCase (`CurrentSong`)
- **Private fields**: _camelCase (`_audioFile`)
- **Parameters**: camelCase (`folderPath`)

### Comments
- Tất cả public classes/methods phải có XML comments (`/// <summary>`)
- Ghi rõ owner của từng file (TV1, TV2, ...)
- TODO comments cho phần chưa hoàn thành: `// TODO: Implement...`

### MVVM
- **Không** xử lý business logic trong code-behind (`.xaml.cs`)
- Mọi tương tác qua `ICommand` và binding
- ViewModels **không** tham chiếu View
- Services **không** tham chiếu WPF types

### Async/Await
- Methods gọi I/O phải async: `async Task<T> MethodNameAsync()`
- Đặt suffix `Async` cho method name

---

## 👥 Phân công owner

| Thành viên | Trách nhiệm chính |
|:--|:--|
| TV1 | Models, Contracts, LibraryService, DI config |
| TV2 | AudioPlayerService, NAudio integration |
| TV3 | PlayerView, PlayerViewModel |
| TV4 | LibraryView, LibraryViewModel |
| TV5 | VisualizerView, VisualizerViewModel |
| TV6 | DbContext, Entities, AnalyticsService, Migrations |

---

## 🐛 Troubleshooting

### Lỗi: "Cannot find NAudio"
```powershell
Install-Package NAudio
```

### Lỗi: "No DbContext found"
```powershell
# Đảm bảo đã add Migration
Add-Migration InitialCreate
Update-Database
```

### Lỗi: "A network-related or instance-specific error"
→ Cài SQL Server Express hoặc bật LocalDB (Visual Studio đã kèm). Kiểm tra connection string đúng instance.

### Lỗi: "Service not registered in DI"
→ Kiểm tra `App.xaml.cs`, đảm bảo service đã được `AddSingleton` hoặc `AddTransient`

### Lỗi build: "Missing using directive"
→ Thêm `using` statement tương ứng (Ctrl+. trong VS để auto-fix)

---

## 📚 Tài liệu tham khảo

- NAudio: https://github.com/naudio/NAudio
- TagLib#: https://github.com/mono/taglib-sharp
- EF Core: https://learn.microsoft.com/en-us/ef/core/
- MVVM Pattern: https://learn.microsoft.com/en-us/dotnet/architecture/maui/mvvm

---

## ✅ Checklist trước khi commit

- [ ] Code build không lỗi
- [ ] Đã thêm XML comments cho public members
- [ ] Đã test thủ công chức năng
- [ ] Không commit file `*.db` hoặc `bin/obj/`
- [ ] Commit message rõ ràng: `[TV1] Add LibraryService import logic`
