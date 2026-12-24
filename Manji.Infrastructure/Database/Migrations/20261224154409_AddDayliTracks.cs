using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddDayliTracks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUSIC_DAILY_TRACKS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DATE = table.Column<DateOnly>(type: "date", nullable: false),
                    TRACK_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GENERATED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MUSIC_DAILY_TRACKS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MUSIC_DAILY_TRACKS_IDENTITY_USERS_USER_ID",
                        column: x => x.USER_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MUSIC_DAILY_TRACKS_MUSIC_TRACKS_TRACK_ID",
                        column: x => x.TRACK_ID,
                        principalTable: "MUSIC_TRACKS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_DAILY_TRACKS_TRACK_ID",
                table: "MUSIC_DAILY_TRACKS",
                column: "TRACK_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MUSIC_DAILY_TRACKS_USER_ID_DATE",
                table: "MUSIC_DAILY_TRACKS",
                columns: new[] { "USER_ID", "DATE" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUSIC_DAILY_TRACKS");
        }
    }
}
