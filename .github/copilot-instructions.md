# Hướng dẫn Copilot cho MusicPlayerApp

Mục đích: cung cấp ngữ cảnh tối thiểu nhưng đủ sâu cho tác nhân AI khi làm việc với ứng dụng WPF (.NET 9) theo MVVM, dùng EF Core, DI, NAudio và TagLib#.

## Bức tranh lớn và kiến trúc
- Loại ứng dụng: WPF, TargetFramework net9.0-windows, UseWPF=true (`Group03.MusicPlayerApp.csproj`).
- Patterns: 3-layer + MVVM.
  - Views: `Group03.MusicPlayerApp/Views/*` (XAML), code-behind chỉ xử lý UI.
  - ViewModels: `Group03.MusicPlayerApp/ViewModels/*` (kế thừa `ViewModelBase`).
  - Services: interface ở `Services/Contracts`, triển khai ở `Services/Implementations`.
  - Data: EF Core trong `Data/` với entity ở `Data/Entities/` và `MusicPlayerDbContext.cs`.
- Luồng dữ liệu: View ⇄ ViewModel (binding, ICommand) ⇄ Services (business) ⇄ DbContext (EF Core SQL Server).
- Dịch vụ chính và vai trò:
  - `IAudioPlayerService` + `AudioPlayerService` (phát nhạc với NAudio, sự kiện PositionChanged/PlaybackFinished).
  - `ILibraryService` + `LibraryService` (import/tìm kiếm bằng TagLib#, playlist còn TODO).
  - `IPlaybackLogicService` + `PlaybackLogicService` (hàng đợi, shuffle, repeat).
  - `IAnalyticsService` + `AnalyticsService` (lịch sử phát, thống kê top).

## Khởi tạo và chạy
- DI cấu hình trong `App.xaml.cs` bằng Microsoft.Extensions.DependencyInjection:
  - `AddDbContext<MusicPlayerDbContext>()`.
  - Services đăng ký Singleton; ViewModels đăng ký Transient (ví dụ: `LibraryViewModel`).
  - Ứng dụng tự áp migration khi khởi động: `db.Database.Migrate()`.
- Connection string: `MusicPlayerDbContext` ưu tiên biến môi trường `MUSICPLAYERAPP_CONNECTION_STRING`; nếu không có thì fallback LocalDB:
  `Server=(localdb)\\MSSQLLocalDB;Database=MusicPlayerDb;Trusted_Connection=True;TrustServerCertificate=True`.
- Build/run (Windows PowerShell):
  - `dotnet restore`; `dotnet build`; `dotnet run` (hoặc F5 trong Visual Studio).
- Thay đổi schema: tạo/cập nhật EF migrations, sau đó chạy app (tự migrate) hoặc apply thủ công:
  - Visual Studio PMC: `Add-Migration <Name>`; `Update-Database`.
  - CLI (nếu đã cấu hình): `dotnet ef migrations add <Name>`; `dotnet ef database update`.

## Quy ước và pattern dự án
- MVVM: không đặt business logic trong code-behind XAML; dùng `RelayCommand`/`RelayCommand<T>` và `AsyncRelayCommand` từ `Helpers/`.
- Mapping: UI `Models/*` tách biệt DB `Data/Entities/*`; chuyển đổi qua `Helpers/EntityModelMapper` (TimeSpan ↔ ticks).
- Xử lý thời gian: Duration/Position là `TimeSpan` trong ViewModel; dùng:
  - `Converters/TimeSpanToSecondsConverter` cho Slider Value/Maximum.
  - `Converters/TimeSpanToStringConverter` để hiển thị mm:ss hoặc hh:mm:ss.
- Hình dạng sự kiện: `IAudioPlayerService.PositionChanged` phát `TimeSpan`; ưu tiên converter nếu UI cần số giây.
- Quy tắc dữ liệu: `SongEntity.FilePath` unique; tìm kiếm dựa Title/Artist có index; PlayHistory cascade delete.

## Điểm tích hợp và ví dụ
- Import thư viện: `LibraryService.ImportSongsFromFolderAsync(folder)` dùng TagLib# đọc metadata, map sang `SongEntity`, lưu qua DbContext.
- Dòng chảy phát nhạc: `IPlaybackLogicService` quản lý queue/next/prev/shuffle/repeat; `IAudioPlayerService` xử lý phát thiết bị và raise events để UI cập nhật tiến độ.
- ViewModel nhận service qua DI (constructor injection). Ví dụ: `LibraryViewModel(ILibraryService)` bind các command như `ImportFolderCommand` (async) và cập nhật `ObservableCollection<Song>`.
- Binding UI: đặt DataContext qua ViewModel resolve từ DI; dùng converter cho TimeSpan; giữ code-behind tối thiểu.

## Lưu ý đặc thù repo
- EF provider: code sử dụng SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`) và LocalDB mặc định. Một số tài liệu cũ nhắc SQLite—hãy tin vào mã nguồn và csproj (SQL Server).
- Auto-migration chạy lúc khởi động; nếu app crash vì DB, kiểm tra biến môi trường connection string và LocalDB.
- Các package MaterialDesign/HandyControl đã có trong csproj; khi dùng control của chúng, nhớ thêm ResourceDictionary trong XAML.
- Khi thêm ViewModel mới, đăng ký trong `App.xaml.cs` (Transient) và resolve bằng DI ở View/Window tương ứng.

## Tệp then chốt
- DI và startup: `Group03.MusicPlayerApp/App.xaml.cs`.
- DbContext và cấu hình EF: `Group03.MusicPlayerApp/Data/MusicPlayerDbContext.cs`.
- Entities: `Data/Entities/SongEntity.cs`, `PlayHistoryEntity.cs`, `PlaylistEntity.cs`.
- Services: `Services/Contracts/*`, `Services/Implementations/*`.
- Helpers và converters UI: `Helpers/*`, `Converters/*`.
- Ví dụ VM và view: `ViewModels/LibraryViewModel.cs`, `Views/LibraryView.xaml`, `Views/MainWindow.xaml`.

Nếu nội dung nào ở trên có vẻ sai (ví dụ: chọn provider DB, đăng ký DI), hãy kiểm tra các tệp được tham chiếu trước và ưu tiên sự thật trong mã nguồn.