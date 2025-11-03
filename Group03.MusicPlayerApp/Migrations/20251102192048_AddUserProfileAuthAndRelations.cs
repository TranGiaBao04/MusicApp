using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group03.MusicPlayerApp.Migrations
{
    /// <inheritdoc />
    public partial class AddUserProfileAuthAndRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLoggedIn",
                table: "UserProfile",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLogin",
                table: "UserProfile",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "UserProfile",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "UserProfile",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "UserProfileId",
                table: "Songs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserProfileId",
                table: "Playlists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "UserProfile",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsLoggedIn", "LastLogin", "Password", "Username" },
                values: new object[] { false, null, "", "user" });

            migrationBuilder.CreateIndex(
                name: "IX_Songs_UserProfileId",
                table: "Songs",
                column: "UserProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Playlists_UserProfileId",
                table: "Playlists",
                column: "UserProfileId");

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

            migrationBuilder.DropIndex(
                name: "IX_Songs_UserProfileId",
                table: "Songs");

            migrationBuilder.DropIndex(
                name: "IX_Playlists_UserProfileId",
                table: "Playlists");

            migrationBuilder.DropColumn(
                name: "IsLoggedIn",
                table: "UserProfile");

            migrationBuilder.DropColumn(
                name: "LastLogin",
                table: "UserProfile");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "UserProfile");

            migrationBuilder.DropColumn(
                name: "Username",
                table: "UserProfile");

            migrationBuilder.DropColumn(
                name: "UserProfileId",
                table: "Songs");

            migrationBuilder.DropColumn(
                name: "UserProfileId",
                table: "Playlists");
        }
    }
}
