using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group03.MusicPlayerApp.Migrations
{
    /// <inheritdoc />
    public partial class AddSecondUserSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "UserProfile",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Bio", "DisplayName", "Email", "Password", "Username" },
                values: new object[] { "Music Administrator", "Admin User", "admin@musicplayer.com", "123", "admin" });

            migrationBuilder.InsertData(
                table: "UserProfile",
                columns: new[] { "Id", "AvatarPath", "Bio", "CreatedDate", "DisplayName", "Email", "IsLoggedIn", "LastLogin", "LastUpdated", "Password", "TotalListeningHours", "TotalPlaylists", "TotalSongs", "Username" },
                values: new object[] { 2, "", "Just another music fan", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "User Two", "user2@musicplayer.com", false, null, new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), "pass2", 0, 0, 0, "user2" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserProfile",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "UserProfile",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Bio", "DisplayName", "Email", "Password", "Username" },
                values: new object[] { "Music lover 🎵", "Margaret", "", "", "user" });
        }
    }
}
