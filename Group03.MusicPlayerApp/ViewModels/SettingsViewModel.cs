using System;
using System.Collections.Generic;
using System.Windows.Input;
using System.Threading.Tasks;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;

namespace Group03.MusicPlayerApp.ViewModels
{
    /// <summary>
    /// ViewModel cho SettingsView - quản lý cài đặt ứng dụng.
    /// Owner: Thành viên 6 (Data & Settings)
    /// 
    /// Chức năng:
    /// - Load/Save settings
    /// - Apply theme/language/fontsize ngay lập tức
    /// - Reset về mặc định
    /// - Validate inputs
    /// </summary>
    public class SettingsViewModel : ViewModelBase
    {
        private readonly ISettingsService _settingsService;
        private AppSettings _settings;
        private string _statusMessage;
        private bool _isBusy;
        private System.Threading.Timer _debounceTimer;

        // ==================== PROPERTIES ====================

        /// <summary>
        /// Settings object chứa tất cả các cài đặt.
        /// Bind two-way với UI controls.
        /// </summary>
        public AppSettings Settings
        {
            get => _settings;
            set
            {
                // Unsubscribe old settings to prevent memory leak
                if (_settings != null)
                {
                    _settings.PropertyChanged -= Settings_PropertyChanged;
                }

                if (SetProperty(ref _settings, value))
                {
                    // Subscribe to new settings for real-time preview
                    if (_settings != null)
                    {
                        _settings.PropertyChanged += Settings_PropertyChanged;
                    }
                }
            }
        }

        /// <summary>
        /// Status message hiển thị ở dưới cùng của view.
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        /// <summary>
        /// Indicates if the ViewModel is busy (saving/loading).
        /// </summary>
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        // ==================== DROPDOWN OPTIONS ====================

        /// <summary>
        /// Danh sách theme options cho ComboBox.
        /// </summary>
        public List<string> ThemeOptions { get; } = new List<string> { "Dark", "Light" };

        /// <summary>
        /// Danh sách language options cho ComboBox.
        /// </summary>
        public List<string> LanguageOptions { get; } = new List<string> { "vi-VN", "en-US" };

        /// <summary>
        /// Danh sách visualizer style options.
        /// 0 = Bars, 1 = Waveform, 2 = Spectrum
        /// </summary>
        public List<VisualizerStyleOption> VisualizerStyleOptions { get; } = new List<VisualizerStyleOption>
        {
            new VisualizerStyleOption { Value = 0, Name = "Bars" },
            new VisualizerStyleOption { Value = 1, Name = "Waveform" },
            new VisualizerStyleOption { Value = 2, Name = "Spectrum" }
        };

        // ==================== COMMANDS ====================

        /// <summary>
        /// Command để lưu settings vào database và apply ngay lập tức.
        /// </summary>
        public ICommand SaveSettingsCommand { get; }

        /// <summary>
        /// Command để reset về giá trị mặc định.
        /// </summary>
        public ICommand ResetToDefaultCommand { get; }

        /// <summary>
        /// Command để chọn thư mục nhạc mặc định.
        /// </summary>
        public ICommand BrowseMusicFolderCommand { get; }

        // ==================== CONSTRUCTOR ====================

        public SettingsViewModel(ISettingsService settingsService)
        {
            _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));

            // Initialize commands
            SaveSettingsCommand = new AsyncRelayCommand(SaveSettingsAsync, () => !IsBusy);
            ResetToDefaultCommand = new AsyncRelayCommand(ResetToDefaultAsync, () => !IsBusy);
            BrowseMusicFolderCommand = new RelayCommand(BrowseMusicFolder, () => !IsBusy);

            // Load settings khi khởi tạo
            _ = LoadSettingsAsync();
        }

        // ==================== METHODS ====================

        /// <summary>
        /// Load settings từ service.
        /// Gọi khi ViewModel khởi tạo hoặc khi cần refresh.
        /// </summary>
        private async Task LoadSettingsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Loading settings...";
                Settings = await _settingsService.LoadSettingsAsync();
                StatusMessage = "Settings loaded successfully.";

                System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] Settings loaded - Theme: {Settings?.Theme}");
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading settings: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] ERROR: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Lưu settings vào database và apply ngay lập tức.
        /// </summary>
        private async Task SaveSettingsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Saving settings...";

                if (Settings == null)
                {
                    StatusMessage = "Error: Settings is null.";
                    return;
                }

                // Validate before saving
                if (!ValidateSettings())
                {
                    StatusMessage = "❌ Please fix validation errors";
                    return;
                }

                await _settingsService.SaveSettingsAsync(Settings);

                StatusMessage = "✅ Settings saved successfully!";
                System.Diagnostics.Debug.WriteLine("[SettingsViewModel] Settings saved.");
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error saving settings: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] ERROR: {ex.Message}");

                DialogHelper.ShowError(
                    $"Could not save settings:\n\n{ex.Message}",
                    "Error"
                );
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ResetToDefaultAsync()
        {
            if (IsBusy) return;

            try
            {
                var result = System.Windows.MessageBox.Show(
                    "Are you sure you want to reset all settings to default?\n\nThis action cannot be undone.",
                    "Confirm Reset",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Question
                );

                if (result != System.Windows.MessageBoxResult.Yes)
                {
                    StatusMessage = "Reset cancelled.";
                    return;
                }

                IsBusy = true;
                StatusMessage = "Resetting to default...";

                await _settingsService.ResetToDefaultAsync();
                await LoadSettingsAsync();

                StatusMessage = "✅ Settings reset to default!";
                System.Diagnostics.Debug.WriteLine("[SettingsViewModel] Settings reset to default.");
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error resetting settings: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] ERROR: {ex.Message}");

                DialogHelper.ShowError(
                    $"Could not reset settings:\n\n{ex.Message}",
                    "Error"
                );
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void BrowseMusicFolder()
        {
            if (IsBusy) return;

            try
            {
                // NOTE: Cần add reference: System.Windows.Forms
                using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
                {
                    dialog.Description = "Select Default Music Folder";
                    dialog.ShowNewFolderButton = true;

                    // Set initial directory nếu đã có
                    if (!string.IsNullOrEmpty(Settings?.DefaultMusicFolder) &&
                        System.IO.Directory.Exists(Settings.DefaultMusicFolder))
                    {
                        dialog.SelectedPath = Settings.DefaultMusicFolder;
                    }

                    if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        if (Settings != null)
                        {
                            Settings.DefaultMusicFolder = dialog.SelectedPath;
                            StatusMessage = $"Default music folder set to: {dialog.SelectedPath}";

                            System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] Default music folder: {dialog.SelectedPath}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error selecting folder: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] ERROR: {ex.Message}");

                DialogHelper.ShowError(
                    $"Could not open folder browser:\n\n{ex.Message}",
                    "Error"
                );
            }
        }

        // ==================== VALIDATION ====================

        /// <summary>
        /// Validate all settings before saving.
        /// </summary>
        private bool ValidateSettings()
        {
            if (Settings == null) return false;

            // Validate VisualizerColor
            if (!IsValidHexColor(Settings.VisualizerColor))
            {
                DialogHelper.ShowError(
                    "Visualizer color must be in format #RRGGBB or #AARRGGBB\n\nExample: #8B5CF6",
                    "Validation Error"
                );
                return false;
            }

            // Validate FontSize range
            if (Settings.FontSize < 10 || Settings.FontSize > 20)
            {
                DialogHelper.ShowError(
                    "Font size must be between 10 and 20",
                    "Validation Error"
                );
                return false;
            }

            // Validate DefaultVolume range
            if (Settings.DefaultVolume < 0 || Settings.DefaultVolume > 1)
            {
                DialogHelper.ShowError(
                    "Default volume must be between 0 and 1",
                    "Validation Error"
                );
                return false;
            }

            // Validate CrossfadeDuration range
            if (Settings.CrossfadeDuration < 0 || Settings.CrossfadeDuration > 10)
            {
                DialogHelper.ShowError(
                    "Crossfade duration must be between 0 and 10 seconds",
                    "Validation Error"
                );
                return false;
            }

            // Validate VisualizerSensitivity range
            if (Settings.VisualizerSensitivity < 0 || Settings.VisualizerSensitivity > 100)
            {
                DialogHelper.ShowError(
                    "Visualizer sensitivity must be between 0 and 100",
                    "Validation Error"
                );
                return false;
            }

            return true;
        }

        /// <summary>
        /// Validate hex color format.
        /// </summary>
        private bool IsValidHexColor(string color)
        {
            if (string.IsNullOrEmpty(color)) return false;

            return System.Text.RegularExpressions.Regex.IsMatch(
                color, @"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{8})$");
        }

        // ==================== EVENT HANDLERS ====================

        /// <summary>
        /// Apply settings ngay khi property thay đổi (real-time preview).
        /// Sử dụng debounce để tránh call quá nhiều lần.
        /// </summary>
        private void Settings_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (Settings == null) return;

            // Dispose old timer
            _debounceTimer?.Dispose();

            // Create new timer (debounce 300ms)
            _debounceTimer = new System.Threading.Timer(_ =>
            {
                System.Windows.Application.Current?.Dispatcher.Invoke(() =>
                {
                    ApplySettingChange(e.PropertyName);
                });
            }, null, 300, System.Threading.Timeout.Infinite);
        }

        /// <summary>
        /// Apply setting change sau khi debounce.
        /// </summary>
        private void ApplySettingChange(string propertyName)
        {
            try
            {
                switch (propertyName)
                {
                    case nameof(Settings.Theme):
                        System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] Theme changed to: {Settings.Theme}");
                        _settingsService.ApplyTheme(Settings.Theme);
                        StatusMessage = $"Theme preview: {Settings.Theme}";
                        break;

                    case nameof(Settings.Language):
                        System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] Language changed to: {Settings.Language}");
                        _settingsService.ApplyLanguage(Settings.Language);
                        StatusMessage = $"Language preview: {Settings.Language}";
                        break;

                    case nameof(Settings.FontSize):
                        System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] FontSize changed to: {Settings.FontSize}");
                        _settingsService.ApplyFontSize(Settings.FontSize);
                        StatusMessage = $"Font size preview: {Settings.FontSize}";
                        break;

                    case nameof(Settings.VisualizerColor):
                        // Validate trước khi preview
                        if (IsValidHexColor(Settings.VisualizerColor))
                        {
                            StatusMessage = $"Color preview: {Settings.VisualizerColor}";
                        }
                        else
                        {
                            StatusMessage = "❌ Invalid color format. Use #RRGGBB";
                        }
                        break;

                    case nameof(Settings.DefaultVolume):
                        StatusMessage = $"Volume preview: {Settings.DefaultVolume:P0}";
                        break;

                    case nameof(Settings.CrossfadeDuration):
                        StatusMessage = $"Crossfade preview: {Settings.CrossfadeDuration}s";
                        break;

                    case nameof(Settings.VisualizerSensitivity):
                        StatusMessage = $"Sensitivity preview: {Settings.VisualizerSensitivity}";
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SettingsViewModel] ERROR applying setting: {ex.Message}");
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        // ==================== CLEANUP ====================

        /// <summary>
        /// Cleanup khi ViewModel bị dispose.
        /// </summary>
        public void Dispose()
        {
            _debounceTimer?.Dispose();

            if (_settings != null)
            {
                _settings.PropertyChanged -= Settings_PropertyChanged;
            }
        }
    }

    /// <summary>
    /// Helper class cho ComboBox binding của VisualizerStyle.
    /// </summary>
    public class VisualizerStyleOption
    {
        public int Value { get; set; }
        public string Name { get; set; }
    }
}