using System.Collections.Generic;
using System.Threading.Tasks;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Services.Contracts
{
    /// <summary>
    /// Interface cho qu?n lý bài hát yêu thích.
    /// Ch?u trách nhi?m: Thêm/xóa favorite, l?y danh sách favorite.
    /// </summary>
    public interface IFavoriteService
    {
        /// <summary>
        /// L?y t?t c? bài hát yêu thích t? database.
        /// </summary>
        /// <returns>Danh sách các bài hát có IsFavorite = true</returns>
        Task<List<Song>> GetFavoriteSongsAsync();

        /// <summary>
        /// Toggle tr?ng thái favorite c?a bài hát.
        /// N?u ?ang là favorite ? xóa kh?i favorite
        /// N?u không ph?i favorite ? thêm vào favorite
        /// </summary>
        /// <param name="songId">ID c?a bài hát</param>
        /// <returns>Tr?ng thái favorite m?i (true = ?ã thêm, false = ?ã xóa)</returns>
        Task<bool> ToggleFavoriteAsync(int songId);

        /// <summary>
        /// Thêm bài hát vào danh sách yêu thích.
        /// </summary>
        /// <param name="songId">ID c?a bài hát</param>
        Task AddToFavoritesAsync(int songId);

        /// <summary>
        /// Xóa bài hát kh?i danh sách yêu thích.
        /// </summary>
        /// <param name="songId">ID c?a bài hát</param>
        Task RemoveFromFavoritesAsync(int songId);

        /// <summary>
        /// Ki?m tra bài hát có ph?i là favorite hay không.
        /// </summary>
        /// <param name="songId">ID c?a bài hát</param>
        /// <returns>True n?u là favorite, False n?u không</returns>
        Task<bool> IsFavoriteAsync(int songId);
    }
}
