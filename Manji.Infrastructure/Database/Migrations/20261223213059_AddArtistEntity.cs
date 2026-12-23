using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddArtistEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.CreateTable(
                name: "MUSIC_ARTISTS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EXTERNAL_ID = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    PICTURE_URL = table.Column<string>(type: "varchar(2048)", unicode: false, maxLength: 2048, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSIC_ARTISTS", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[EXTERNAL_ID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_ARTISTS_EXTERNAL_ID",
                table: "MUSIC_ARTISTS",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[EXTERNAL_ID] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUSIC_ARTISTS");

            migrationBuilder.DropIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES",
                column: "EXTERNAL_ID",
                unique: true);
        }
    }
}
