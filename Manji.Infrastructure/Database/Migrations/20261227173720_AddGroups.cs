using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GALLERY_COLLECTIONS_NAME",
                table: "GALLERY_COLLECTIONS");

            migrationBuilder.AddColumn<Guid>(
                name: "GROUP_ID",
                table: "GALLERY_COLLECTIONS",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "IDENTITY_GROUPS",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CREATED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CREATED_BY_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IDENTITY_GROUPS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_IDENTITY_GROUPS_IDENTITY_USERS_CREATED_BY_ID",
                        column: x => x.CREATED_BY_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IDENTITY_GROUP_MEMBERS",
                columns: table => new
                {
                    GROUP_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    USER_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ROLE = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    JOINED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IDENTITY_GROUP_MEMBERS", x => new { x.GROUP_ID, x.USER_ID });
                    table.ForeignKey(
                        name: "FK_IDENTITY_GROUP_MEMBERS_IDENTITY_GROUPS_GROUP_ID",
                        column: x => x.GROUP_ID,
                        principalTable: "IDENTITY_GROUPS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IDENTITY_GROUP_MEMBERS_IDENTITY_USERS_USER_ID",
                        column: x => x.USER_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GALLERY_COLLECTIONS_GROUP_ID_NAME",
                table: "GALLERY_COLLECTIONS",
                columns: new[] { "GROUP_ID", "NAME" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IDENTITY_GROUP_MEMBERS_USER_ID",
                table: "IDENTITY_GROUP_MEMBERS",
                column: "USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_IDENTITY_GROUPS_CREATED_BY_ID",
                table: "IDENTITY_GROUPS",
                column: "CREATED_BY_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_GALLERY_COLLECTIONS_IDENTITY_GROUPS_GROUP_ID",
                table: "GALLERY_COLLECTIONS",
                column: "GROUP_ID",
                principalTable: "IDENTITY_GROUPS",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GALLERY_COLLECTIONS_IDENTITY_GROUPS_GROUP_ID",
                table: "GALLERY_COLLECTIONS");

            migrationBuilder.DropTable(
                name: "IDENTITY_GROUP_MEMBERS");

            migrationBuilder.DropTable(
                name: "IDENTITY_GROUPS");

            migrationBuilder.DropIndex(
                name: "IX_GALLERY_COLLECTIONS_GROUP_ID_NAME",
                table: "GALLERY_COLLECTIONS");

            migrationBuilder.DropColumn(
                name: "GROUP_ID",
                table: "GALLERY_COLLECTIONS");

            migrationBuilder.CreateIndex(
                name: "IX_GALLERY_COLLECTIONS_NAME",
                table: "GALLERY_COLLECTIONS",
                column: "NAME",
                unique: true);
        }
    }
}
