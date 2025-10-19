// Trong file: App.xaml.cs
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Group03.MusicPlayerApp.Data;
using Group03.MusicPlayerApp.Services.Contracts;
using Group03.MusicPlayerApp.Services.Implementations;
using Group03.MusicPlayerApp.ViewModels;
using Group03.MusicPlayerApp.Views;

namespace Group03.MusicPlayerApp
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;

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