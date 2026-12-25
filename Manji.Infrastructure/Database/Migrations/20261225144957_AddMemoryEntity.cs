using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddMemoryEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GALLERY_MEMORIES",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CAPTION = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CREATED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    COLLECTION_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FILE_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TRACK_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CREATED_BY_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GALLERY_MEMORIES", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GALLERY_MEMORIES_FILES_STORED_FILES_FILE_ID",
                        column: x => x.FILE_ID,
                        principalTable: "FILES_STORED_FILES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GALLERY_MEMORIES_GALLERY_COLLECTIONS_COLLECTION_ID",
                        column: x => x.COLLECTION_ID,
                        principalTable: "GALLERY_COLLECTIONS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GALLERY_MEMORIES_IDENTITY_USERS_CREATED_BY_ID",
                        column: x => x.CREATED_BY_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GALLERY_MEMORIES_MUSIC_TRACKS_TRACK_ID",
                        column: x => x.TRACK_ID,
                        principalTable: "MUSIC_TRACKS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GALLERY_MEMORIES_COLLECTION_ID_CREATED_AT",
                table: "GALLERY_MEMORIES",
                columns: new[] { "COLLECTION_ID", "CREATED_AT" });

            migrationBuilder.CreateIndex(
                name: "IX_GALLERY_MEMORIES_CREATED_BY_ID",
                table: "GALLERY_MEMORIES",
                column: "CREATED_BY_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GALLERY_MEMORIES_FILE_ID",
                table: "GALLERY_MEMORIES",
                column: "FILE_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GALLERY_MEMORIES_TRACK_ID",
                table: "GALLERY_MEMORIES",
                column: "TRACK_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GALLERY_MEMORIES");
        }
    }
}
