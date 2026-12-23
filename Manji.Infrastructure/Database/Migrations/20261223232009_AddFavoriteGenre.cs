using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddFavoriteGenre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUSIC_FAVORITE_GENRES",
                columns: table => new
                {
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GENRE_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ADDED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSIC_FAVORITE_GENRES", x => new { x.USER_ID, x.GENRE_ID });
                    table.ForeignKey(
                        name: "FK_MUSIC_FAVORITE_GENRES_MUSIC_GENRES_GENRE_ID",
                        column: x => x.GENRE_ID,
                        principalTable: "MUSIC_GENRES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_FAVORITE_GENRES_GENRE_ID",
                table: "MUSIC_FAVORITE_GENRES",
                column: "GENRE_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUSIC_FAVORITE_GENRES");
        }
    }
}
