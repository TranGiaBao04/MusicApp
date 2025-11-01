using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Group03.MusicPlayerApp.Data;
using Group03.MusicPlayerApp.Data.Entities;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using MaterialDesignThemes.Wpf;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Implementation cho qu?n lý cài ??t ?ng d?ng.
    /// Owner: Thành viên 6 (Data & Settings)
    /// 
    /// LOGIC:
    /// - App ch? có 1 settings record (Id = 1)
    /// - Load settings khi kh?i ??ng, cache trong memory
    /// - Save settings khi user thay ??i
    /// - Apply theme/language/fontsize ngay l?p t?c
    /// 
    /// ? FIX: Dùng IServiceScopeFactory ?? tránh DbContext threading issue
    /// </summary>
    public class SettingsService : ISettingsService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private AppSettings _currentSettings;

        public AppSettings CurrentSettings => _currentSettings;

        public SettingsService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        // ==================== CRUD OPERATIONS ====================

        /// <summary>
        /// Load settings t? database.
        /// N?u ch?a có, t?o m?i v?i giá tr? m?c ??nh.
        /// </summary>
        public async Task<AppSettings> LoadSettingsAsync()
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<MusicPlayerDbContext>();

                // Tìm settings record (ch? có 1 record duy nh?t v?i Id = 1)
                var entity = await dbContext.AppSettings
          .FirstOrDefaultAsync(s => s.Id == 1);

                if (entity == null)
                {
                    // Ch?a có settings ? t?o m?i v?i giá tr? m?c ??nh
                    System.Diagnostics.Debug.WriteLine("[SettingsService] No settings found. Creating default settings...");

                    entity = new AppSettingsEntity
                    {
                        Id = 1,
                        Theme = "Dark",
                        Language = "vi-VN",
                        FontSize = 14,
                        DefaultVolume = 0.5f,
                        AutoPlay = false,
                        CrossfadeDuration = 0,
                        VisualizerStyle = 0,
                        VisualizerColor = "#8B5CF6",
                        VisualizerSensitivity = 50,
                        DefaultMusicFolder = "",
                        AutoScanOnStartup = false,
                        LastUpdated = DateTime.Now
                    };

                    dbContext.AppSettings.Add(entity);
                    await dbContext.SaveChangesAsync();

                    System.Diagnostics.Debug.WriteLine("[SettingsService] Default settings created and saved.");
                }

                // Map entity ? model và cache
                _currentSettings = EntityModelMapper.ToModel(entity);

                System.Diagnostics.Debug.WriteLine($"[SettingsService] Settings loaded - Theme: {_currentSettings.Theme}, Language: {_currentSettings.Language}");

                return _currentSettings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SettingsService] ERROR loading settings: {ex.Message}");

                // Fallback: tr? v? settings m?c ??nh (không l?u vào DB)
                _currentSettings = new AppSettings
                {
                    Id = 1,
                    Theme = "Dark",
                    Language = "vi-VN",
                    FontSize = 14,
                    DefaultVolume = 0.5f,
                    AutoPlay = false,
                    CrossfadeDuration = 0,
                    VisualizerStyle = 0,
                    VisualizerColor = "#8B5CF6",
                    VisualizerSensitivity = 50,
                    DefaultMusicFolder = "",
                    AutoScanOnStartup = false,
                    LastUpdated = DateTime.Now
                };

                return _currentSettings;
            }
        }

        /// <summary>
        /// L?u settings vào database.
        /// </summary>
        public async Task SaveSettingsAsync(AppSettings settings)
        {
            try
            {
                if (settings == null)
                    throw new ArgumentNullException(nameof(settings));

                System.Diagnostics.Debug.WriteLine($"[SettingsService] Saving settings - Theme: {settings.Theme}, Language: {settings.Language}");

                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<MusicPlayerDbContext>();

                // Map model ? entity
                var entity = EntityModelMapper.ToEntity(settings);

                // Update trong database
                var existing = await dbContext.AppSettings.FindAsync(entity.Id);

                if (existing != null)
                {
                    // Update existing record
                    dbContext.Entry(existing).CurrentValues.SetValues(entity);
                }
                else
                {
                    // Thêm m?i (tr??ng h?p hi?m khi x?y ra)
                    dbContext.AppSettings.Add(entity);
                }

                await dbContext.SaveChangesAsync();

                // Update cache
                _currentSettings = settings;

                System.Diagnostics.Debug.WriteLine("[SettingsService] Settings saved successfully.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SettingsService] ERROR saving settings: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Reset v? giá tr? m?c ??nh.
        /// </summary>
        public async Task ResetToDefaultAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("[SettingsService] Resetting to default settings...");

                var defaultSettings = new AppSettings
                {
                    Id = 1,
                    Theme = "Dark",
                    Language = "vi-VN",
                    FontSize = 14,
                    DefaultVolume = 0.5f,
                    AutoPlay = false,
                    CrossfadeDuration = 0,
                    VisualizerStyle = 0,
                    VisualizerColor = "#8B5CF6",
                    VisualizerSensitivity = 50,
                    DefaultMusicFolder = "",
                    AutoScanOnStartup = false,
                    LastUpdated = DateTime.Now
                };

                await SaveSettingsAsync(defaultSettings);

                // Apply ngay l?p t?c
                ApplyTheme(defaultSettings.Theme);
                ApplyLanguage(defaultSettings.Language);
                ApplyFontSize(defaultSettings.FontSize);

                System.Diagnostics.Debug.WriteLine("[SettingsService] Reset completed.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SettingsService] ERROR resetting settings: {ex.Message}");
                throw;
            }
        }

        // ==================== SPECIFIC OPERATIONS ====================

        /// <summary>
        /// Áp d?ng theme (Dark/Light) cho ?ng d?ng.
        /// S? d?ng MaterialDesignThemes ?? switch theme.
        /// </summary>
        public void ApplyTheme(string theme)
        {
            try
            {
                if (string.IsNullOrEmpty(theme))
                    theme = "Dark";

                System.Diagnostics.Debug.WriteLine($"[SettingsService] Applying theme: {theme}");

                // ? FIX: Ki?m tra Application.Current không null và ?ang trên UI thread
                if (Application.Current == null)
                {
                    System.Diagnostics.Debug.WriteLine("[SettingsService] Application.Current is null, skipping theme apply.");
                    return;
                }

                // ? IMPLEMENT THEME SWITCHING v?i MaterialDesign
                Application.Current.Dispatcher.Invoke(() =>
                {
                    try
                    {
                        var paletteHelper = new PaletteHelper();
                        var currentTheme = paletteHelper.GetTheme();

                        // Set base theme (Light or Dark)
                        var baseTheme = theme.Equals("Dark", StringComparison.OrdinalIgnoreCase)
                        ? BaseTheme.Dark
                        : BaseTheme.Light;

                        currentTheme.SetBaseTheme(baseTheme);

                        // Apply theme
                        paletteHelper.SetTheme(currentTheme);

                        System.Diagnostics.Debug.WriteLine($"[SettingsService] Theme applied successfully: {theme}");
                    }
                    catch (Exception innerEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[SettingsService] ERROR in Dispatcher.Invoke: {innerEx.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SettingsService] ERROR applying theme: {ex.Message}");
            }
        }

        /// <summary>
        /// Áp d?ng ngôn ng? cho ?ng d?ng.
        /// Thay ??i Culture và ResourceDictionary.
        /// </summary>
        public void ApplyLanguage(string language)
        {
            try
            {
                if (string.IsNullOrEmpty(language))
                    language = "vi-VN";

                System.Diagnostics.Debug.WriteLine($"[SettingsService] Applying language: {language}");

                // Set culture cho app
                var culture = new System.Globalization.CultureInfo(language);
                System.Threading.Thread.CurrentThread.CurrentCulture = culture;
                System.Threading.Thread.CurrentThread.CurrentUICulture = culture;

                // TODO: Load language resource dictionary khi có
                // Ví d?: Resources/Languages/vi-VN.xaml, en-US.xaml

                System.Diagnostics.Debug.WriteLine($"[SettingsService] Language applied: {language}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SettingsService] ERROR applying language: {ex.Message}");
            }
        }

        /// <summary>
        /// Áp d?ng font size cho ?ng d?ng.
        /// Set resources ?? t?t c? controls bind ???c.
        /// </summary>
        public void ApplyFontSize(int fontSize)
        {
            try
            {
                // Clamp giá tr? h?p l?
                fontSize = Math.Clamp(fontSize, 10, 20);

                System.Diagnostics.Debug.WriteLine($"[SettingsService] Applying font size: {fontSize}");

                // ? FIX: Ki?m tra Application.Current không null
                if (Application.Current == null)
                {
                    System.Diagnostics.Debug.WriteLine("[SettingsService] Application.Current is null, skipping font size apply.");
                    return;
                }

                // ? Set font size trong Application.Resources
                Application.Current.Dispatcher.Invoke(() =>
                {
                    try
                    {
                        Application.Current.Resources["AppFontSize"] = (double)fontSize;
                        Application.Current.Resources["AppFontSizeLarge"] = (double)(fontSize + 4);
                        Application.Current.Resources["AppFontSizeSmall"] = (double)(fontSize - 2);

                        System.Diagnostics.Debug.WriteLine($"[SettingsService] Font size applied: {fontSize}");
                    }
                    catch (Exception innerEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"[SettingsService] ERROR in Dispatcher.Invoke: {innerEx.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SettingsService] ERROR applying font size: {ex.Message}");
            }
        }
    }
}
