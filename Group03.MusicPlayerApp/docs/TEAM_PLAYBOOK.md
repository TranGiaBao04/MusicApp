# 👥 TEAM PLAYBOOK – MusicPlayerApp

Mục tiêu: Mỗi thành viên biết rõ mình làm gì, giao tiếp/nhận gì từ ai, và tiêu chí hoàn thành cụ thể.

## Vai trò & trách nhiệm

### 1) Team Lead & Backend Architect (TV1)
- Sở hữu: Models, Service contracts, DI wiring, LibraryService
- Giao tiếp: 
  - Cung cấp interfaces cho UI (TV3/TV4/TV5)
  - Trao đổi schema/mapping với Data (TV6)
- Deliverables:
  - `Models/Song.cs`, `Models/Playlist.cs`
  - `Services/Contracts/*.cs`
  - `Services/Implementations/LibraryService.cs`
  - DI trong `App.xaml.cs`
- DoD:
  - Import folder chạy với TagLib#; danh sách bài trả về đủ Title/Artist/Album/Duration/FilePath

### 2) Playback Engine Engineer (TV2)
- Sở hữu: Audio engine (NAudio), sự kiện vị trí, hoàn tất bài
- Giao tiếp:
  - Cung cấp `IAudioPlayerService` cho PlayerViewModel (TV3)
  - Hỗ trợ FFT cho Visualizer (TV5)
- Deliverables:
  - `Services/Contracts/IAudioPlayerService.cs`
  - `Services/Implementations/AudioPlayerService.cs`
  - Console demo NAudio
- DoD:
  - Load/Play/Pause/Stop hoạt động; PositionChanged 100ms; PlaybackFinished khi hết bài

### 3) Main Player UI Specialist (TV3)
- Sở hữu: PlayerView, PlayerViewModel, binding thời gian/âm lượng
- Giao tiếp:
  - Nhận `IAudioPlayerService` từ DI
  - Nhận `IPlaybackLogicService` để điều khiển queue
- Deliverables:
  - `Views/PlayerView.xaml`, `ViewModels/PlayerViewModel.cs`
  - Icons + trạng thái Shuffle/Repeat rõ ràng
- DoD:
  - Double-click từ Library phát bài; các nút Play/Pause/Next/Prev/Seek/Volume mượt

### 4) Library & Playlist UI Specialist (TV4)
- Sở hữu: LibraryView + playlist CRUD cơ bản
- Giao tiếp:
  - Nhận `ILibraryService` từ DI
  - Emit sự kiện chọn bài cho Player (qua VM mediator hoặc event aggregator đơn giản)
- Deliverables:
  - `Views/LibraryView.xaml`, `ViewModels/LibraryViewModel.cs`
- DoD:
  - Import → hiển thị danh sách; tạo playlist → thêm/xóa bài; double-click phát bài

### 5) Special Features Engineer (TV5)
- Sở hữu: Visualizer UI/VM; kết nối FFT khi sẵn sàng
- Giao tiếp:
  - Nhận FFT từ `IAudioPlayerService`
- Deliverables:
  - `Views/VisualizerView.xaml`, `ViewModels/VisualizerViewModel.cs`
- DoD:
  - Hiệu ứng cột chạy; nếu có FFT: phản ứng theo nhạc

### 6) Data & Intelligence Engineer (TV6)
- Sở hữu: EF Core (SQL Server), Entities, Migrations, AnalyticsService
- Giao tiếp:
  - Nhận mapping yêu cầu từ TV1
- Deliverables:
  - `Data/Entities/*.cs`, `MusicPlayerDbContext.cs`
  - `Services/Contracts/IAnalyticsService.cs`, `Services/Implementations/AnalyticsService.cs`
- DoD:
  - DB tạo thành công; LogPlayHistory hoạt động; truy vấn thống kê trả kết quả

---

## Handoffs (bàn giao giữa vai trò)
- TV1 → TV3/4/5: Interfaces + DI sẵn để UI dùng mock ngay từ GĐ1
- TV2 → TV3/5: `IAudioPlayerService` mock → implementation thật (giữ cùng contract)
- TV6 → TV1: Entities/DbContext ổn định để import và playlist chạy
- TV4 → TV3: sự kiện “bài được chọn” (chuyển sang Player)

---

## Definition of Done (chung)
- Build không lỗi, chạy được trên máy demo
- Có tests thủ công nhanh (script demo 15–20 phút)
- Logging tối thiểu cho lỗi I/O, báo lỗi thân thiện
- Code theo MVVM, không logic nghiệp vụ trong code-behind
