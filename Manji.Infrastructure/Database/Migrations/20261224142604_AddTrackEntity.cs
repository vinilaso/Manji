using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddTrackEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUSIC_TRACKS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TITLE = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EXTERNAL_ID = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    URL = table.Column<string>(type: "varchar(2048)", unicode: false, maxLength: 2048, nullable: true),
                    DURATION_IN_SECONDS = table.Column<int>(type: "int", nullable: true),
                    PREVIEW_URL = table.Column<string>(type: "varchar(2048)", unicode: false, maxLength: 2048, nullable: true),
                    ARTIST_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ALBUM_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CREATED_BY_USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CREATED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ORIGIN = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSIC_TRACKS", x => x.ID);
                    table.CheckConstraint("CK_TRACKS_DURATION_IN_SECONDS", "[DURATION_IN_SECONDS] IS NULL OR [DURATION_IN_SECONDS] >= 0");
                    table.CheckConstraint("CK_TRACKS_ORIGIN_EXTERNAL_ID", "([ORIGIN] = 'Catalog' AND [EXTERNAL_ID] IS NOT NULL AND [URL] IS NOT NULL) OR ([ORIGIN] = 'Manual' AND [EXTERNAL_ID] IS NULL)");
                    table.ForeignKey(
                        name: "FK_MUSIC_TRACKS_IDENTITY_USERS_CREATED_BY_USER_ID",
                        column: x => x.CREATED_BY_USER_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MUSIC_TRACKS_MUSIC_ALBUMS_ALBUM_ID",
                        column: x => x.ALBUM_ID,
                        principalTable: "MUSIC_ALBUMS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MUSIC_TRACKS_MUSIC_ARTISTS_ARTIST_ID",
                        column: x => x.ARTIST_ID,
                        principalTable: "MUSIC_ARTISTS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_TRACKS_ALBUM_ID",
                table: "MUSIC_TRACKS",
                column: "ALBUM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_TRACKS_ARTIST_ID",
                table: "MUSIC_TRACKS",
                column: "ARTIST_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_TRACKS_ARTIST_ID_TITLE",
                table: "MUSIC_TRACKS",
                columns: new[] { "ARTIST_ID", "TITLE" },
                unique: true,
                filter: "[ORIGIN] = 'Manual'");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_TRACKS_CREATED_BY_USER_ID",
                table: "MUSIC_TRACKS",
                column: "CREATED_BY_USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_TRACKS_EXTERNAL_ID",
                table: "MUSIC_TRACKS",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[ORIGIN] = 'Catalog'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUSIC_TRACKS");
        }
    }
}
