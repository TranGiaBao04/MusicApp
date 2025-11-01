using System.Collections.Generic;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Services.Contracts
{
    /// <summary>
    /// Interface cho logic điều khiển hàng đợi phát nhạc (queue).
    /// Chịu trách nhiệm: Quản lý Next/Previous, Shuffle, Repeat mode.
    /// KHÔNG phụ trách audio device (đó là việc của IAudioPlayerService).
    /// Owner: Thành viên 1 (Team Lead) hoặc Thành viên 2 (nếu có thời gian)
    /// </summary>
    public interface IPlaybackLogicService
    {
        // ==================== PROPERTIES ====================

        /// <summary>
        /// Bài hát đang phát hiện tại.
        /// </summary>
        Song CurrentSong { get; }

        /// <summary>
        /// Hàng đợi các bài hát sẽ phát.
        /// </summary>
        List<Song> Queue { get; }

        // ==================== METHODS ====================

        /// <summary>
        /// Đặt hàng đợi mới (ví dụ: chọn playlist hoặc danh sách tìm kiếm).
        /// </summary>
        /// <param name="songs">Danh sách bài hát</param>
        void SetQueue(List<Song> songs);

        /// <summary>
        /// Lấy bài hát tiếp theo theo logic Repeat mode hiện tại.
        /// </summary>
        /// <returns>Bài hát tiếp theo hoặc null nếu hết hàng đợi</returns>
        Song GetNextSong();

        /// <summary>
        /// Lấy bài hát trước đó.
        /// </summary>
        /// <returns>Bài hát trước hoặc null nếu đã ở đầu hàng đợi</returns>
        Song GetPreviousSong();

        /// <summary>
        /// Xáo trộn hàng đợi (Shuffle).
        /// </summary>
        void Shuffle();

        /// <summary>
        /// Đặt chế độ Repeat: None, RepeatOne, RepeatAll.
        /// </summary>
        /// <param name="mode">Chế độ repeat</param>
        void SetRepeatMode(RepeatMode mode);

        /// <summary>
        /// Set bài hát hiện tại theo Song instance.
        /// Tìm bài hát trong queue và cập nhật current index.
        /// </summary>
        /// <param name="song">Bài hát cần set</param>
        /// <returns>True nếu tìm thấy và set thành công</returns>
        bool SetCurrentSong(Song song);

        void InsertNext(Song song);
    }

    /// <summary>
    /// Chế độ Repeat.
    /// - None: Phát hết hàng đợi rồi dừng.
    /// - RepeatOne: Lặp lại bài hiện tại mãi mãi.
    /// - RepeatAll: Phát hết hàng đợi rồi quay lại đầu.
    /// </summary>
    public enum RepeatMode
    {
        None,
        RepeatOne,
        RepeatAll
    }
}
