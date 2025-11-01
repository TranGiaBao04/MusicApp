using System;

namespace Group03.MusicPlayerApp.Data.Entities
{
    /// <summary>
    /// Entity cho cài đặt ứng dụng.
  /// Chỉ có 1 record duy nhất (Id = 1) cho single-user app.
 /// </summary>
    public class AppSettingsEntity
    {
      public int Id { get; set; } = 1;
        
      // Appearance Settings
        public string Theme { get; set; } = "Dark"; // "Dark" hoặc "Light"
        public string Language { get; set; } = "vi-VN"; // "vi-VN" hoặc "en-US"
        public int FontSize { get; set; } = 14;
        
        // Playback Settings
        public float DefaultVolume { get; set; } = 0.5f;
        public bool AutoPlay { get; set; } = false;
        public int CrossfadeDuration { get; set; } = 0; // seconds
        
        // Visualizer Settings
        public int VisualizerStyle { get; set; } = 0; // 0=Bars, 1=Waveform, 2=Spectrum
        public string VisualizerColor { get; set; } = "#8B5CF6";
        public int VisualizerSensitivity { get; set; } = 50; // 0-100
        
        // Library Settings
        public string DefaultMusicFolder { get; set; } = "";
        public bool AutoScanOnStartup { get; set; } = false;
        public string SupportedFormats { get; set; } = "mp3,flac,wav"; // comma-separated
        
        // Timestamps
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
