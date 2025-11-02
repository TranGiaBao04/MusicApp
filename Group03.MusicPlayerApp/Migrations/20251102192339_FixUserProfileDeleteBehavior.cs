using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group03.MusicPlayerApp.Migrations
{
    /// <inheritdoc />
    public partial class FixUserProfileDeleteBehavior : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Playlists_UserProfile_UserProfileId",
                table: "Playlists");

            migrationBuilder.DropForeignKey(
                name: "FK_Songs_UserProfile_UserProfileId",
                table: "Songs");

            migrationBuilder.AddForeignKey(
                name: "FK_Playlists_UserProfile_UserProfileId",
                table: "Playlists",
                column: "UserProfileId",
                principalTable: "UserProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Songs_UserProfile_UserProfileId",
                table: "Songs",
                column: "UserProfileId",
                principalTable: "UserProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Playlists_UserProfile_UserProfileId",
                table: "Playlists");

            migrationBuilder.DropForeignKey(
                name: "FK_Songs_UserProfile_UserProfileId",
                table: "Songs");

            migrationBuilder.AddForeignKey(
                name: "FK_Playlists_UserProfile_UserProfileId",
                table: "Playlists",
                column: "UserProfileId",
                principalTable: "UserProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Songs_UserProfile_UserProfileId",
                table: "Songs",
                column: "UserProfileId",
                principalTable: "UserProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
