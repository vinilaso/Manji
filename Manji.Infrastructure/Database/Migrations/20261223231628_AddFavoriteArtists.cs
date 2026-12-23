using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddFavoriteArtists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUSIC_FAVORITE_ARTISTS",
                columns: table => new
                {
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ARTIST_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ADDED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSIC_FAVORITE_ARTISTS", x => new { x.USER_ID, x.ARTIST_ID });
                    table.ForeignKey(
                        name: "FK_MUSIC_FAVORITE_ARTISTS_MUSIC_ARTISTS_ARTIST_ID",
                        column: x => x.ARTIST_ID,
                        principalTable: "MUSIC_ARTISTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_FAVORITE_ARTISTS_ARTIST_ID",
                table: "MUSIC_FAVORITE_ARTISTS",
                column: "ARTIST_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUSIC_FAVORITE_ARTISTS");
        }
    }
}
