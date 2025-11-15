// Trong file: App.xaml.cs
using Group03.MusicPlayerApp.Data;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Services.Implementations;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using System.Windows;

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
            // WPF app: appsettings.json phải nằm trong output directory (bin/Debug/net9.0-windows/)
            var basePath = AppDomain.CurrentDomain.BaseDirectory; // Thư mục executable
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
                .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true) // Đọc Local nếu có
                .AddEnvironmentVariables() // Ưu tiên biến môi trường cao nhất
                .Build();

            var services = new ServiceCollection();

            // ==================== DATABASE CONTEXT ====================
            // BẬT DATABASE: Bỏ comment để kết nối SQL Server
            services.AddDbContext<MusicPlayerDbContext>(options =>
  options.UseSqlServer(
      configuration.GetConnectionString("MusicPlayerDb")
        ?? throw new InvalidOperationException("Connection string 'MusicPlayerDb' not found.")
              )
  );

            // ==================== SERVICES ====================
            // CHUYỂN SANG REAL SERVICES (không dùng Mock nữa)
            services.AddSingleton<IAudioPlayerService, AudioPlayerService>();
            services.AddSingleton<ILibraryService, LibraryService>();
            // Authentication service (simple/plain-text as requested)
            services.AddSingleton<IAuthService, AuthService>();
            services.AddSingleton<IPlaybackLogicService, PlaybackLogicService>();
            services.AddSingleton<IAnalyticsService, AnalyticsService>();
            services.AddSingleton<IFavoriteService, FavoriteService>();
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<AppSettings>();

            // ==================== VIEWMODELS ====================
            services.AddSingleton<PlayerViewModel>();
            services.AddTransient<PlayerView>();
            services.AddSingleton<LibraryViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<LoginDialog>();
            services.AddSingleton<PlaylistViewModel>();
            services.AddSingleton<FavoriteViewModel>(); // ✅ THÊM FavoriteViewModel
            services.AddSingleton<SettingsViewModel>(); // ✅ THÊM SettingsViewModel
            services.AddTransient<LibraryView>();
            services.AddTransient<PlaylistView>();
            services.AddTransient<FavoriteView>(); // ✅ THÊM FavoriteView
            services.AddTransient<SettingsView>(); // ✅ THÊM SettingsView
            services.AddSingleton<VisualizerViewModel>();
            services.AddTransient<RecentlyPlayedViewModel>(); // ← THÊM

            // Profile view + VM
            services.AddTransient<ProfileViewModel>();
            services.AddTransient<ProfileView>();

            // MainWindow (Singleton)
            services.AddSingleton<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();

            // ==================== APPLY EF CORE MIGRATIONS ====================
            // BẬT AUTO-MIGRATION: Database sẽ tự động tạo khi app chạy
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<MusicPlayerDbContext>();

                    // Log connection string để debug
                    var connString = configuration.GetConnectionString("MusicPlayerDb");
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Connection String: {connString}");

                    // Test connection
                    bool canConnect = db.Database.CanConnect();
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] Can Connect: {canConnect}");

                    // Apply migrations
                    db.Database.Migrate();
                    System.Diagnostics.Debug.WriteLine("[DEBUG] Migration completed successfully!");

                    // ✅ ĐÃ TẮT MessageBox - chỉ ghi log vào Debug Output
                    // MessageBox chỉ hiện khi có lỗi (ở catch block bên dưới)
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ERROR creating database:\n\n{ex.Message}\n\nInner Exception:\n{ex.InnerException?.Message}",
                   "Database Error",
                   MessageBoxButton.OK,
               MessageBoxImage.Error);
                throw;
            }

            // ==================== SHOW LOGIN (REQUIRE AUTH) THEN MAIN WINDOW ====================
            // Create the main window instance but do not show it yet. We show a modal LoginDialog first.
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();

            // Prepare and show login dialog (modal). If user cancels/fails -> exit app.
            using (var scope = _serviceProvider.CreateScope())
            {
                var loginDialog = scope.ServiceProvider.GetRequiredService<LoginDialog>();
                var loginVm = scope.ServiceProvider.GetRequiredService<LoginViewModel>();

                // Wire ViewModel
                loginDialog.DataContext = loginVm;

                // Do NOT set Owner to mainWindow because mainWindow has not been shown yet
                // Setting Owner to a not-yet-shown Window throws InvalidOperationException.
                // Instead, center the login dialog on screen and keep it independent.
                loginDialog.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
                loginDialog.ShowInTaskbar = false;

                var loginResult = loginDialog.ShowDialog();
                if (loginResult != true)
                {
                    // User cancelled or login failed -> shut down application
                    Application.Current.Shutdown();
                    return;
                }
            }

            // If login succeeded, subscribe to Loaded and show main window
            mainWindow.Loaded += async (s, args) =>
            {
                await LoadAndApplySettingsAsync();
            };

            mainWindow.Show();
        }

        /// <summary>
        /// ✅ FIX: Load và apply settings sau khi MainWindow đã được hiển thị
        /// </summary>
        private async Task LoadAndApplySettingsAsync()
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var settingsService = scope.ServiceProvider.GetRequiredService<ISettingsService>();

                    // Load settings từ database (async)
                    var settings = await settingsService.LoadSettingsAsync();

                    // Apply settings ngay lập tức (bây giờ UI thread đã sẵn sàng)
                    settingsService.ApplyTheme(settings.Theme);
                    settingsService.ApplyLanguage(settings.Language);
                    settingsService.ApplyFontSize(settings.FontSize);

                    System.Diagnostics.Debug.WriteLine($"[App] Settings loaded and applied - Theme: {settings.Theme}, FontSize: {settings.FontSize}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[App] ERROR loading settings: {ex.Message}");
                // Không crash app nếu settings lỗi, dùng mặc định
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}