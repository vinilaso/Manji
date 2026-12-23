using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddGenreEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUSIC_GENRES",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TITLE = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EXTERNAL_ID = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSIC_GENRES", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES",
                column: "EXTERNAL_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_TITLE",
                table: "MUSIC_GENRES",
                column: "TITLE",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUSIC_GENRES");
        }
    }
}
