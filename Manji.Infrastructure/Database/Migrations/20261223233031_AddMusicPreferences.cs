using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddMusicPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUSIC_PREFERENCES",
                columns: table => new
                {
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UPDATED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSIC_PREFERENCES", x => x.USER_ID);
                    table.ForeignKey(
                        name: "FK_MUSIC_PREFERENCES_IDENTITY_USERS_USER_ID",
                        column: x => x.USER_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_MUSIC_FAVORITE_ARTISTS_MUSIC_PREFERENCES_USER_ID",
                table: "MUSIC_FAVORITE_ARTISTS",
                column: "USER_ID",
                principalTable: "MUSIC_PREFERENCES",
                principalColumn: "USER_ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MUSIC_FAVORITE_GENRES_MUSIC_PREFERENCES_USER_ID",
                table: "MUSIC_FAVORITE_GENRES",
                column: "USER_ID",
                principalTable: "MUSIC_PREFERENCES",
                principalColumn: "USER_ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MUSIC_FAVORITE_ARTISTS_MUSIC_PREFERENCES_USER_ID",
                table: "MUSIC_FAVORITE_ARTISTS");

            migrationBuilder.DropForeignKey(
                name: "FK_MUSIC_FAVORITE_GENRES_MUSIC_PREFERENCES_USER_ID",
                table: "MUSIC_FAVORITE_GENRES");

            migrationBuilder.DropTable(
                name: "MUSIC_PREFERENCES");
        }
    }
}
