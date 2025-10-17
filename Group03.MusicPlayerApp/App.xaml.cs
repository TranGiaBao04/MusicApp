using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Group03.MusicPlayerApp.Data;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Services.Implementations;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Views;

namespace Group03.MusicPlayerApp
{
    /// <summary>
    /// Entry point của ứng dụng.
    /// Cấu hình Dependency Injection (DI) ở đây.
    /// Owner: Thành viên 1 (Team Lead)
    /// 
    /// HƯỚNG DẪN:
    /// 1. Cài NuGet: Microsoft.Extensions.DependencyInjection
    /// 2. Đăng ký tất cả services và ViewModels trong OnStartup
    /// 3. Lấy MainWindow từ ServiceProvider để hiển thị
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;
        
        /// <summary>
        /// Được gọi khi ứng dụng khởi động.
        /// Cấu hình DI container và hiển thị MainWindow.
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // ==================== SETUP DI CONTAINER ====================
            var services = new ServiceCollection();
            
            // DbContext (Scoped - mỗi request tạo instance mới)
            services.AddDbContext<MusicPlayerDbContext>();
            
            // Services (Singleton - dùng chung 1 instance xuyên suốt app)
            services.AddSingleton<IAudioPlayerService, AudioPlayerService>();
            services.AddSingleton<ILibraryService, LibraryService>();
            services.AddSingleton<IPlaybackLogicService, PlaybackLogicService>();
            services.AddSingleton<IAnalyticsService, AnalyticsService>();
            
            // ViewModels (Transient - mỗi lần lấy tạo instance mới)
            // TODO: Uncomment khi tạo các ViewModel
            // services.AddTransient<PlayerViewModel>();
            // services.AddTransient<LibraryViewModel>();
            // services.AddTransient<VisualizerViewModel>();
            
            // MainWindow (Singleton)
            services.AddSingleton<MainWindow>();
            
            // Build ServiceProvider
            _serviceProvider = services.BuildServiceProvider();
            
            // ==================== SHOW MAIN WINDOW ====================
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
        
        /// <summary>
        /// Được gọi khi ứng dụng tắt.
        /// Dispose ServiceProvider để giải phóng tài nguyên.
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
