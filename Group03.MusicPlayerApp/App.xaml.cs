// Trong file: App.xaml.cs
using System.Windows;
using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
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
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // ==================== CONFIGURATION SETUP ====================
            // Đọc cấu hình từ appsettings.json, appsettings.Development.json, và appsettings.Local.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
                .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true) // Đọc Local nếu có
                .AddEnvironmentVariables() // Ưu tiên biến môi trường cao nhất
                .Build();

            var services = new ServiceCollection();

            // ==================== DATABASE CONTEXT (COMMENTED OUT FOR TESTING) ====================
            // Comment out phần này khi test không cần database
            /*
            services.AddDbContext<MusicPlayerDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("MusicPlayerDb") 
                    ?? throw new InvalidOperationException("Connection string 'MusicPlayerDb' not found.")
                )
            );
            */

            // ==================== SERVICES ====================
            // ===== TEST MODE: DÙNG MOCK SERVICES THAY VÌ REAL SERVICES =====
            services.AddSingleton<IAudioPlayerService, AudioPlayerService>();
            services.AddSingleton<ILibraryService, MockLibraryService>(); // Mock - không cần DB
            services.AddSingleton<IPlaybackLogicService, PlaybackLogicService>();
            services.AddSingleton<IAnalyticsService, MockAnalyticsService>(); // Mock - không cần DB
            // ===============================================================

            // ==================== VIEWMODELS ====================
            services.AddTransient<PlayerViewModel>();
            services.AddTransient<PlayerView>();
            services.AddTransient<LibraryViewModel>();
            services.AddTransient<PlaylistViewModel>();  // ← Thêm PlaylistViewModel
            // services.AddTransient<VisualizerViewModel>();

            // MainWindow (Singleton)
            services.AddSingleton<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();

            // ==================== APPLY EF CORE MIGRATIONS (COMMENTED OUT) ====================
            // Comment out phần này khi test không cần database
            /*
            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<MusicPlayerDbContext>();
                db.Database.Migrate();
            }
            */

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