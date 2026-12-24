using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddCollectionEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GALLERY_COLLECTIONS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CREATED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CREATED_BY_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GALLERY_COLLECTIONS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_GALLERY_COLLECTIONS_IDENTITY_USERS_CREATED_BY_ID",
                        column: x => x.CREATED_BY_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GALLERY_COLLECTIONS_CREATED_BY_ID",
                table: "GALLERY_COLLECTIONS",
                column: "CREATED_BY_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GALLERY_COLLECTIONS_NAME",
                table: "GALLERY_COLLECTIONS",
                column: "NAME",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GALLERY_COLLECTIONS");
        }
    }
}
