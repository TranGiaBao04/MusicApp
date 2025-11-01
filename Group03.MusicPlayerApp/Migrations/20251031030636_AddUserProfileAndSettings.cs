using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group03.MusicPlayerApp.Migrations
{
    /// <inheritdoc />
    public partial class AddUserProfileAndSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Theme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FontSize = table.Column<int>(type: "int", nullable: false),
                    DefaultVolume = table.Column<float>(type: "real", nullable: false),
                    AutoPlay = table.Column<bool>(type: "bit", nullable: false),
                    CrossfadeDuration = table.Column<int>(type: "int", nullable: false),
                    VisualizerStyle = table.Column<int>(type: "int", nullable: false),
                    VisualizerColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VisualizerSensitivity = table.Column<int>(type: "int", nullable: false),
                    DefaultMusicFolder = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AutoScanOnStartup = table.Column<bool>(type: "bit", nullable: false),
                    SupportedFormats = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserProfile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvatarPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalSongs = table.Column<int>(type: "int", nullable: false),
                    TotalPlaylists = table.Column<int>(type: "int", nullable: false),
                    TotalListeningHours = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfile", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AppSettings",
                columns: new[] { "Id", "AutoPlay", "AutoScanOnStartup", "CrossfadeDuration", "DefaultMusicFolder", "DefaultVolume", "FontSize", "Language", "LastUpdated", "SupportedFormats", "Theme", "VisualizerColor", "VisualizerSensitivity", "VisualizerStyle" },
                values: new object[] { 1, false, false, 0, "", 0.5f, 14, "vi-VN", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mp3,flac,wav", "Dark", "#8B5CF6", 50, 0 });

            migrationBuilder.InsertData(
                table: "UserProfile",
                columns: new[] { "Id", "AvatarPath", "Bio", "CreatedDate", "DisplayName", "Email", "LastUpdated", "TotalListeningHours", "TotalPlaylists", "TotalSongs" },
                values: new object[] { 1, "", "Music lover 🎵", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Margaret", "", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0, 0, 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettings");

            migrationBuilder.DropTable(
                name: "UserProfile");
        }
    }
}
