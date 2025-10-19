// Trong file: App.xaml.cs
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Group03.MusicPlayerApp.Data;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Services.Implementations;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Views;

namespace Group03.MusicPlayerApp
{
    public partial class App : Application
    {

    private ServiceProvider? _serviceProvider;
        
        /// <summary>
        /// Được gọi khi ứng dụng khởi động.
        /// Cấu hình DI container và hiển thị MainWindow.
        /// </summary>>>>>>>> Stashed changes
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            services.AddDbContext<MusicPlayerDbContext>();

            services.AddSingleton<IAudioPlayerService, AudioPlayerService>();
            services.AddSingleton<ILibraryService, LibraryService>();
            services.AddSingleton<IPlaybackLogicService, PlaybackLogicService>();
            services.AddSingleton<IAnalyticsService, AnalyticsService>();

            // ==========================================================
            // SỬA LỖI Ở ĐÂY: BỎ COMMENT DÒNG NÀY ĐỂ ĐĂNG KÝ VIEWMODEL
            // ==========================================================
            // services.AddTransient<PlayerViewModel>();
            services.AddTransient<LibraryViewModel>(); // <-- SỬA Ở ĐÂY
                                                       // services.AddTransient<VisualizerViewModel>();

            // MainWindow (Singleton)
            services.AddSingleton<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();

            
            // ==================== APPLY EF CORE MIGRATIONS ====================
            // Tự động tạo/cập nhật database schema khi app khởi động
            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<MusicPlayerDbContext>();
                db.Database.Migrate();
            }

            // ==================== SHOW MAIN WINDOW ====================
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}