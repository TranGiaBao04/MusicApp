using System.Threading.Tasks;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Services.Contracts
{
    /// <summary>
    /// Interface cho quản lý cài đặt ứng dụng.
    /// Chịu trách nhiệm: Load/Save settings, Apply theme, Apply language.
    /// Owner: Thành viên 6 (Data & Settings)
    /// 
    /// NOTE: App chỉ có 1 settings record duy nhất (Id = 1) trong database.
    /// </summary>
    public interface ISettingsService
    {
        // ==================== CRUD OPERATIONS ====================

        /// <summary>
        /// Load settings từ database.
        /// Nếu chưa có record nào, tạo mới với giá trị mặc định.
        /// </summary>
        /// <returns>AppSettings object</returns>
        Task<AppSettings> LoadSettingsAsync();

        /// <summary>
        /// Lưu settings vào database.
        /// </summary>
        /// <param name="settings">Settings cần lưu</param>
        Task SaveSettingsAsync(AppSettings settings);

        /// <summary>
        /// Reset về giá trị mặc định.
        /// </summary>
        Task ResetToDefaultAsync();

        // ==================== SPECIFIC OPERATIONS ====================

        /// <summary>
        /// Áp dụng theme (Dark/Light) cho ứng dụng.
        /// </summary>
        /// <param name="theme">"Dark" hoặc "Light"</param>
        void ApplyTheme(string theme);

        /// <summary>
        /// Áp dụng ngôn ngữ cho ứng dụng.
        /// </summary>
        /// <param name="language">"vi-VN" hoặc "en-US"</param>
        void ApplyLanguage(string language);

        /// <summary>
        /// Áp dụng font size cho ứng dụng.
        /// </summary>
        /// <param name="fontSize">Font size (10-20)</param>
        void ApplyFontSize(int fontSize);

        /// <summary>
        /// Lấy setting hiện tại mà không load từ DB (cached).
        /// </summary>
        AppSettings CurrentSettings { get; }
    }
}
