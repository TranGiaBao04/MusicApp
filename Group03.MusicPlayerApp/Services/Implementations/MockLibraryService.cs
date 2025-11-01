using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Mock implementation c?a ILibraryService ?? test UI mà không c?n database.
    /// Tr? v? empty list ho?c success message.
    /// Owner: TV3 (Testing)
    /// </summary>
    public class MockLibraryService : ILibraryService
    {
        public Task<List<Song>> GetAllSongsAsync()
        {
            // Tr? v? empty list - UI s? dùng mock data trong LibraryViewModel
            return Task.FromResult(new List<Song>());
        }

        // C?P NH?T: Thêm overload m?i v?i IProgress và CancellationToken
        public Task<List<Song>> ImportSongsFromFolderAsync(
            string folderPath,
            IProgress<(int current, int total, string fileName)> progress = null,
            CancellationToken cancellationToken = default)
        {
            // Mock: Gi? l?p import thành công
            // Báo cáo progress gi?
            progress?.Report((0, 0, "Mock import - no real files"));
            return Task.FromResult(new List<Song>());
        }

        public Task<List<Song>> SearchSongsAsync(string searchText)
        {
            return Task.FromResult(new List<Song>());
        }

        public Task<Song?> GetSongByIdAsync(int songId)
        {
            return Task.FromResult<Song?>(null);
        }

        public Task AddSongAsync(Song song)
        {
            return Task.CompletedTask;
        }

        public Task UpdateSongAsync(Song song)
        {
            return Task.CompletedTask;
        }

        public Task DeleteSongAsync(int songId)
        {
            return Task.CompletedTask;
        }

        // Playlist methods
        public Task<List<Playlist>> GetAllPlaylistsAsync()
        {
            return Task.FromResult(new List<Playlist>());
        }

        public Task<Playlist> CreatePlaylistAsync(string name)
        {
            // Tr? v? playlist gi?
            return Task.FromResult(new Playlist
            {
                Id = 1,
                Name = name,
                Description = "",
                CreatedDate = DateTime.Now,
                Songs = new System.Collections.ObjectModel.ObservableCollection<Song>()
            });
        }

        public Task DeletePlaylistAsync(int playlistId)
        {
            return Task.CompletedTask;
        }

        public Task AddSongToPlaylistAsync(int playlistId, Song song)
        {
            return Task.CompletedTask;
        }

        public Task RemoveSongFromPlaylistAsync(int playlistId, int songId)
        {
            return Task.CompletedTask;
        }
    }
}
