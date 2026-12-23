using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddArtistOrigin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MUSIC_ARTISTS_EXTERNAL_ID",
                table: "MUSIC_ARTISTS");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CREATED_AT",
                table: "MUSIC_ARTISTS",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<Guid>(
                name: "CREATED_BY_USER_ID",
                table: "MUSIC_ARTISTS",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ORIGIN",
                table: "MUSIC_ARTISTS",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_ARTISTS_CREATED_BY_USER_ID",
                table: "MUSIC_ARTISTS",
                column: "CREATED_BY_USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_ARTISTS_EXTERNAL_ID",
                table: "MUSIC_ARTISTS",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[ORIGIN] = 'Catalog'");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_ARTISTS_NAME",
                table: "MUSIC_ARTISTS",
                column: "NAME",
                unique: true,
                filter: "[ORIGIN] = 'Manual'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ARTISTS_ORIGIN_EXTERNAL_ID",
                table: "MUSIC_ARTISTS",
                sql: "([ORIGIN] = 'Catalog' AND [EXTERNAL_ID] IS NOT NULL) OR ([ORIGIN] = 'Manual' AND [EXTERNAL_ID] IS NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK_MUSIC_ARTISTS_IDENTITY_USERS_CREATED_BY_USER_ID",
                table: "MUSIC_ARTISTS",
                column: "CREATED_BY_USER_ID",
                principalTable: "IDENTITY_USERS",
                principalColumn: "ID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MUSIC_ARTISTS_IDENTITY_USERS_CREATED_BY_USER_ID",
                table: "MUSIC_ARTISTS");

            migrationBuilder.DropIndex(
                name: "IX_MUSIC_ARTISTS_CREATED_BY_USER_ID",
                table: "MUSIC_ARTISTS");

            migrationBuilder.DropIndex(
                name: "IX_MUSIC_ARTISTS_EXTERNAL_ID",
                table: "MUSIC_ARTISTS");

            migrationBuilder.DropIndex(
                name: "IX_MUSIC_ARTISTS_NAME",
                table: "MUSIC_ARTISTS");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ARTISTS_ORIGIN_EXTERNAL_ID",
                table: "MUSIC_ARTISTS");

            migrationBuilder.DropColumn(
                name: "CREATED_AT",
                table: "MUSIC_ARTISTS");

            migrationBuilder.DropColumn(
                name: "CREATED_BY_USER_ID",
                table: "MUSIC_ARTISTS");

            migrationBuilder.DropColumn(
                name: "ORIGIN",
                table: "MUSIC_ARTISTS");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_ARTISTS_EXTERNAL_ID",
                table: "MUSIC_ARTISTS",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[EXTERNAL_ID] IS NOT NULL");
        }
    }
}
