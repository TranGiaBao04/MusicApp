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
            _queue = new List<Song>(songs);
            _currentIndex = 0;
        }
        
        public Song GetNextSong()
        {
            // TODO: Implement logic theo RepeatMode
            // - RepeatOne: trả về CurrentSong
            // - RepeatAll: next → nếu hết thì quay về đầu
            // - None: next → nếu hết thì trả null
            
            if (_queue.Count == 0) return null;
            
            if (_repeatMode == RepeatMode.RepeatOne)
            {
                return CurrentSong;
            }
            
            _currentIndex++;
            
            if (_currentIndex >= _queue.Count)
            {
                if (_repeatMode == RepeatMode.RepeatAll)
                {
                    _currentIndex = 0;
                }
                else
                {
                    _currentIndex = _queue.Count - 1;
                    return null; // Hết hàng đợi
                }
            }
            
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
        }
    }
}
