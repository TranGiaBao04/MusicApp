using System;
using System.Collections.Generic;
using System.Linq;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Implementation cho logic điều khiển hàng đợi phát nhạc.
    /// Owner: Thành viên 1 hoặc 2
    /// 
    /// TODO LIST:
    /// [Giai đoạn 2] Implement GetNextSong/GetPreviousSong theo RepeatMode
    /// [Giai đoạn 2] Implement Shuffle (dùng Random hoặc Fisher-Yates)
    /// [Giai đoạn 3] Persist current index khi đóng app (optional)
    /// </summary>
    public class PlaybackLogicService : IPlaybackLogicService
    {
        private List<Song> _queue = new List<Song>();
        private int _currentIndex = -1;
        private RepeatMode _repeatMode = RepeatMode.None;

        // ==================== PROPERTIES ====================

        public Song CurrentSong => _currentIndex >= 0 && _currentIndex < _queue.Count
            ? _queue[_currentIndex]
            : null;

        public List<Song> Queue => _queue;

        // ==================== METHODS ====================

        public void SetQueue(List<Song> songs)
        {
            if (songs == null || songs.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[PlaybackLogicService] SetQueue called with empty list");
                _queue = new List<Song>();
                _currentIndex = -1;
                return;
            }

            _queue = new List<Song>(songs);
            _currentIndex = 0;
            System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] Queue set with {_queue.Count} songs. Current index: {_currentIndex}");
        }

        public Song GetNextSong()
        {
            System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] GetNextSong called - Queue: {_queue.Count}, CurrentIndex: {_currentIndex}, RepeatMode: {_repeatMode}");

            if (_queue.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[PlaybackLogicService] Queue is empty - returning null");
                return null;
            }

            if (_repeatMode == RepeatMode.RepeatOne)
            {
                System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] RepeatOne mode - returning same song: '{CurrentSong?.Title}'");
                return CurrentSong;
            }

            _currentIndex++;
            System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] Incremented index to: {_currentIndex}");

            if (_currentIndex >= _queue.Count)
            {
                if (_repeatMode == RepeatMode.RepeatAll)
                {
                    _currentIndex = 0;
                    System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] RepeatAll mode - wrapping to start: '{CurrentSong?.Title}'");
                }
                else
                {
                    _currentIndex = _queue.Count - 1;
                    System.Diagnostics.Debug.WriteLine("[PlaybackLogicService] Reached end of queue (None mode) - returning null");
                    return null; // Hết hàng đợi
                }
            }

            System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] Returning next song: '{CurrentSong?.Title}'");
            return CurrentSong;
        }

        public Song GetPreviousSong()
        {
            if (_queue.Count == 0) return null;

            _currentIndex--;
            if (_currentIndex < 0)
            {
                _currentIndex = 0;
                return CurrentSong;
            }

            return CurrentSong;
        }

        public void Shuffle()
        {
            // TODO: Implement Fisher-Yates shuffle
            // Lưu ý: giữ nguyên bài hiện tại ở vị trí đầu để không bị ngắt

            if (_queue.Count <= 1) return;

            var random = new Random();
            var currentSong = CurrentSong;

            // Fisher-Yates shuffle
            for (int i = _queue.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                var temp = _queue[i];
                _queue[i] = _queue[j];
                _queue[j] = temp;
            }

            // Đưa bài hiện tại về đầu
            if (currentSong != null)
            {
                _queue.Remove(currentSong);
                _queue.Insert(0, currentSong);
                _currentIndex = 0;
            }
        }

        public void SetRepeatMode(RepeatMode mode)
        {
            _repeatMode = mode;
            System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] Repeat mode set to: {mode}");
        }

        public bool SetCurrentSong(Song song)
        {
            if (song == null || _queue.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("[PlaybackLogicService] SetCurrentSong failed - song is null or queue is empty");
                return false;
            }

            // Tìm index của bài hát trong queue
            var index = _queue.FindIndex(s => s.Id == song.Id);

            if (index >= 0)
            {
                _currentIndex = index;
                System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] Current song set to index {index}: '{song.Title}'");
                return true;
            }

            System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] Song '{song.Title}' (ID: {song.Id}) not found in queue");
            return false;
        }

        public void InsertNext(Song song)
        {
            if (song == null) return;

            // Nếu queue chưa có, khởi tạo
            if (_queue == null)
                _queue = new List<Song>();

            // Nếu chưa có bài nào đang phát (_currentIndex = -1)
            // thì thêm vào đầu và set currentIndex = 0
            if (_currentIndex == -1)
            {
                _queue.Insert(0, song);
                _currentIndex = 0;
                System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] Queue empty, added '{song.Title}' as first song.");
                return;
            }

            // Nếu đang phát bài nào đó, thêm bài vào ngay sau
            int insertIndex = Math.Clamp(_currentIndex + 1, 0, _queue.Count);
            _queue.Insert(insertIndex, song);
            System.Diagnostics.Debug.WriteLine($"[PlaybackLogicService] Inserted '{song.Title}' at position {insertIndex} (current={_currentIndex}).");
        }

    }
}
