using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class GenreExternalIdNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.AlterColumn<string>(
                name: "EXTERNAL_ID",
                table: "MUSIC_GENRES",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[EXTERNAL_ID] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.AlterColumn<string>(
                name: "EXTERNAL_ID",
                table: "MUSIC_GENRES",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[EXTERNAL_ID] IS NOT NULL");
        }
    }
}
