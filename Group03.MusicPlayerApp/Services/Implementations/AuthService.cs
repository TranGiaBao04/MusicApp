using System;
using System.Linq;
using System.Threading.Tasks;
using Group03.MusicPlayerApp.Data;
using Group03.MusicPlayerApp.Data.Entities;
using Group03.MusicPlayerApp.Helpers;
using Group03.MusicPlayerApp.Models;
using Group03.MusicPlayerApp.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Group03.MusicPlayerApp.Services.Implementations
{
    /// <summary>
    /// Simple authentication service (plain-text password as requested).
    /// Responsibilities:
    /// - Login by username/password
    /// - Logout
    /// - Expose current user (in-memory model)
    /// Note: This service persists IsLoggedIn and LastLogin to database.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly MusicPlayerDbContext _dbContext;

        // Cached model for quick access by UI
        public UserProfile? CurrentUser { get; private set; }

        public event Action<UserProfile?>? CurrentUserChanged;

        public AuthService(MusicPlayerDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            
            // Auto-load current logged in user if exists
            LoadCurrentLoggedInUser();
        }

        /// <summary>
        /// Loads current logged in user from database on service initialization
        /// </summary>
        private void LoadCurrentLoggedInUser()
        {
            try
            {
                var loggedInUser = _dbContext.UserProfile
                    .FirstOrDefault(u => u.IsLoggedIn);
                
                if (loggedInUser != null)
                {
                    CurrentUser = EntityModelMapper.ToModel(loggedInUser);
                    CurrentUserChanged?.Invoke(CurrentUser);
                    System.Diagnostics.Debug.WriteLine($"[DEBUG] AuthService auto-loaded user: {CurrentUser.DisplayName}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[DEBUG] AuthService: No logged in user found");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DEBUG] AuthService LoadCurrentLoggedInUser error: {ex.Message}");
            }
        }

        public async Task<UserProfile?> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("username is required", nameof(username));

            // Use case-insensitive username comparison
            var userEntity = await _dbContext.UserProfile
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());

            if (userEntity == null)
            {
                return null; // not found
            }

            // Plain-text match (INSECURE - per user's instruction)
            if (userEntity.Password != (password ?? string.Empty))
            {
                return null; // invalid password
            }

            // Calculate user statistics
            await UpdateUserStatisticsAsync(userEntity);

            // Mark this user as logged in and update LastLogin
            userEntity.IsLoggedIn = true;
            userEntity.LastLogin = DateTime.UtcNow;

            // Optionally mark others as logged out (single active session semantics)
            var others = _dbContext.UserProfile.Where(u => u.Id != userEntity.Id && u.IsLoggedIn).ToList();
            foreach (var o in others)
            {
                o.IsLoggedIn = false;
            }

            await _dbContext.SaveChangesAsync();

            CurrentUser = EntityModelMapper.ToModel(userEntity);
            CurrentUserChanged?.Invoke(CurrentUser);
            return CurrentUser;
        }

        public async Task LogoutAsync()
        {
            if (CurrentUser == null) return;

            var userEntity = await _dbContext.UserProfile.FindAsync(CurrentUser.Id);
            if (userEntity != null)
            {
                userEntity.IsLoggedIn = false;
                await _dbContext.SaveChangesAsync();
            }

            CurrentUser = null;
            CurrentUserChanged?.Invoke(null);
        }

        /// <summary>
        /// Updates user statistics like TotalSongs, TotalPlaylists, TotalListeningHours
        /// </summary>
        private async Task UpdateUserStatisticsAsync(UserProfileEntity userEntity)
        {
            // Count songs owned by this user
            var totalSongs = await _dbContext.Songs.CountAsync(s => s.UserProfileId == userEntity.Id);
            
            // Count playlists owned by this user
            var totalPlaylists = await _dbContext.Playlists.CountAsync(p => p.UserProfileId == userEntity.Id);
            
            // For now, set listening hours to 0 since PlayHistory doesn't have UserProfileId yet
            // TODO: Add UserProfileId to PlayHistoryEntity or calculate differently
            var totalListeningHours = 0;

            // Update entity
            userEntity.TotalSongs = totalSongs;
            userEntity.TotalPlaylists = totalPlaylists;
            userEntity.TotalListeningHours = totalListeningHours;
            userEntity.LastUpdated = DateTime.UtcNow;
        }
    }
}
