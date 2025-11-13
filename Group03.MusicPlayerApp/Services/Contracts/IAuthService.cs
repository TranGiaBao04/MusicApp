using System.Threading.Tasks;
using Group03.MusicPlayerApp.Models;

namespace Group03.MusicPlayerApp.Services.Contracts
{
    public interface IAuthService
    {
        /// <summary>
        /// Current logged in user (null if none)
        /// </summary>
        UserProfile? CurrentUser { get; }

        /// <summary>
        /// Raised when CurrentUser changes (login/logout or service initializes)
        /// </summary>
        event System.Action<UserProfile?>? CurrentUserChanged;

        Task<UserProfile?> LoginAsync(string username, string password);

        Task LogoutAsync();
    }
}
