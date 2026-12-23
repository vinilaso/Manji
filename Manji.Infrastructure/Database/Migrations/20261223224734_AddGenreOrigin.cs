using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddGenreOrigin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CREATED_AT",
                table: "MUSIC_GENRES",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<Guid>(
                name: "CREATED_BY_USER_ID",
                table: "MUSIC_GENRES",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ORIGIN",
                table: "MUSIC_GENRES",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_CREATED_BY_USER_ID",
                table: "MUSIC_GENRES",
                column: "CREATED_BY_USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[ORIGIN] = 'Catalog'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_GENRES_ORIGIN_EXTERNAL_ID",
                table: "MUSIC_GENRES",
                sql: "([ORIGIN] = 'Catalog' AND [EXTERNAL_ID] IS NOT NULL) OR ([ORIGIN] = 'Manual' AND [EXTERNAL_ID] IS NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK_MUSIC_GENRES_IDENTITY_USERS_CREATED_BY_USER_ID",
                table: "MUSIC_GENRES",
                column: "CREATED_BY_USER_ID",
                principalTable: "IDENTITY_USERS",
                principalColumn: "ID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MUSIC_GENRES_IDENTITY_USERS_CREATED_BY_USER_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.DropIndex(
                name: "IX_MUSIC_GENRES_CREATED_BY_USER_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.DropIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.DropCheckConstraint(
                name: "CK_GENRES_ORIGIN_EXTERNAL_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.DropColumn(
                name: "CREATED_AT",
                table: "MUSIC_GENRES");

            migrationBuilder.DropColumn(
                name: "CREATED_BY_USER_ID",
                table: "MUSIC_GENRES");

            migrationBuilder.DropColumn(
                name: "ORIGIN",
                table: "MUSIC_GENRES");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_GENRES_EXTERNAL_ID",
                table: "MUSIC_GENRES",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[EXTERNAL_ID] IS NOT NULL");
        }
    }
}
