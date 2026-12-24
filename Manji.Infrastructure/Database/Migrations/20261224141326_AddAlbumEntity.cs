using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddAlbumEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUSIC_ALBUMS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TITLE = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EXTERNAL_ID = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    PICTURE_URL = table.Column<string>(type: "varchar(2048)", unicode: false, maxLength: 2048, nullable: true),
                    CREATED_BY_USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CREATED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ORIGIN = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSIC_ALBUMS", x => x.ID);
                    table.CheckConstraint("CK_ALBUMS_ORIGIN_EXTERNAL_ID", "([ORIGIN] = 'Catalog' AND [EXTERNAL_ID] IS NOT NULL) OR ([ORIGIN] = 'Manual' AND [EXTERNAL_ID] IS NULL)");
                    table.ForeignKey(
                        name: "FK_MUSIC_ALBUMS_IDENTITY_USERS_CREATED_BY_USER_ID",
                        column: x => x.CREATED_BY_USER_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_ALBUMS_CREATED_BY_USER_ID",
                table: "MUSIC_ALBUMS",
                column: "CREATED_BY_USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_ALBUMS_EXTERNAL_ID",
                table: "MUSIC_ALBUMS",
                column: "EXTERNAL_ID",
                unique: true,
                filter: "[ORIGIN] = 'Catalog'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUSIC_ALBUMS");
        }
    }
}
