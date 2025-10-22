# ⚡ QUICK START - Setup trong 5 phút

## Bước 1: Cài NuGet Packages

Mở **Package Manager Console** trong Visual Studio, chạy lần lượt:

```powershell
Install-Package NAudio -Version 2.2.1
Install-Package TagLibSharp -Version 2.3.0
Install-Package Microsoft.EntityFrameworkCore -Version 9.0.0
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 9.0.10
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 9.0.0
Install-Package Microsoft.Extensions.DependencyInjection -Version 9.0.0
```

## Bước 2: Tạo Database

Vẫn trong Package Manager Console:

```powershell
Add-Migration InitialCreate
Update-Database
```

Bạn sẽ thấy file `musicplayer.db` xuất hiện trong `bin/Debug/net9.0-windows/`

## Bước 3: Chạy thử

Nhấn **F5** hoặc:

```powershell
dotnet run
```

Nếu chạy không lỗi → Setup thành công! ✅

---

## 📋 Checklist cho từng thành viên

### TV1 (Team Lead)
- [x] Models/Song.cs ✅ (đã có sẵn)
- [x] Models/Playlist.cs ✅ (đã có sẵn)
- [x] Services/Contracts/*.cs ✅ (đã có sẵn)
- [x] App.xaml.cs DI config ✅ (đã có sẵn)
- [ ] Services/Implementations/LibraryService.cs → Implement import logic

### TV2 (Playback Engine)
- [x] Services/Contracts/IAudioPlayerService.cs ✅ (đã có sẵn)
- [ ] Services/Implementations/AudioPlayerService.cs → Tích hợp NAudio
- [ ] Test NAudio trong console app nhỏ

### TV3 (Player UI)
- [ ] Views/PlayerView.xaml → Thiết kế UI
- [ ] ViewModels/PlayerViewModel.cs → Tạo commands + binding

### TV4 (Library UI)
- [ ] Views/LibraryView.xaml → Thiết kế UI
- [ ] ViewModels/LibraryViewModel.cs → Tạo commands + binding

### TV5 (Visualizer)
- [ ] Views/VisualizerView.xaml → Thiết kế UI
- [ ] ViewModels/VisualizerViewModel.cs → Mock animation

### TV6 (Data Engineer)
- [x] Data/Entities/*.cs ✅ (đã có sẵn)
- [x] Data/MusicPlayerDbContext.cs ✅ (đã có sẵn)
- [ ] Chạy migration thành công
- [ ] Services/Implementations/AnalyticsService.cs → Implement queries

---

## 🎯 Mục tiêu ngày đầu tiên

- [ ] Tất cả cài packages thành công
- [ ] Database chạy được (migration OK)
- [ ] App build và chạy không lỗi (kể cả chưa có UI)
- [ ] Mỗi người commit 1 file đầu tiên lên Git

---

## 🆘 Cần giúp đỡ?

Mở `docs/TEAM_PLAYBOOK.md` hoặc hỏi ngay trong group chat!
