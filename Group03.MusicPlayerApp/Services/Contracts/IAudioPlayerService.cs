using System;
using System.Threading.Tasks;

namespace Group03.MusicPlayerApp.Services.Contracts
{
    /// <summary>
    /// Interface cho audio playback engine (NAudio).
    /// Chịu trách nhiệm: Load file nhạc, Play/Pause/Stop, theo dõi vị trí, cung cấp FFT cho visualizer.
    /// Owner: Thành viên 2 (Playback Engine Engineer)
    /// </summary>
    public interface IAudioPlayerService
    {
        // ==================== PROPERTIES ====================
        
        /// <summary>
        /// Trạng thái đang phát nhạc hay không.
        /// </summary>
        bool IsPlaying { get; }
        
        /// <summary>
        /// Tổng thời lượng bài hát hiện tại.
        /// </summary>
        TimeSpan Duration { get; }
        
        /// <summary>
        /// Vị trí hiện tại trong bài hát (có thể set để Seek).
        /// </summary>
        TimeSpan Position { get; set; }
        
        /// <summary>
        /// Âm lượng từ 0.0 đến 1.0.
        /// </summary>
        float Volume { get; set; }
        
        // ==================== EVENTS ====================
        
        /// <summary>
        /// Sự kiện phát ra khi vị trí phát thay đổi (khoảng 100ms/lần).
        /// UI dùng để cập nhật thanh tiến trình.
        /// </summary>
        event EventHandler<TimeSpan> PositionChanged;
        
        /// <summary>
        /// Sự kiện phát ra khi bài hát kết thúc.
        /// PlaybackLogicService dùng để tự động chuyển bài tiếp theo.
        /// </summary>
        event EventHandler PlaybackFinished;
        
        // ==================== METHODS ====================
        
        /// <summary>
        /// Load file nhạc từ đường dẫn. Tự động dừng bài cũ nếu đang phát.
        /// </summary>
        /// <param name="filePath">Đường dẫn tuyệt đối đến file MP3/WAV</param>
        Task LoadAsync(string filePath);
        
        /// <summary>
        /// Bắt đầu phát nhạc (hoặc tiếp tục nếu đang Pause).
        /// </summary>
        void Play();
        
        /// <summary>
        /// Tạm dừng phát nhạc (giữ nguyên vị trí).
        /// </summary>
        void Pause();
        
        /// <summary>
        /// Dừng phát nhạc và đặt lại Position về 0.
        /// </summary>
        void Stop();
        
        /// <summary>
        /// Lấy dữ liệu FFT (Fast Fourier Transform) cho visualizer.
        /// Trả về mảng float chứa cường độ tần số.
        /// </summary>
        /// <returns>Mảng float[1024] hoặc null nếu không có dữ liệu</returns>
        float[] GetFFTData();
    }
}
