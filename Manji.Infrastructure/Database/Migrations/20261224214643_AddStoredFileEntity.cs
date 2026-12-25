using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredFileEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FILES_STORED_FILES",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    KIND = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    STORAGE_PATH = table.Column<string>(type: "varchar(260)", unicode: false, maxLength: 260, nullable: false),
                    ORIGINAL_FILE_NAME = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CONTENT_TYPE = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    SIZE_IN_BYTES = table.Column<long>(type: "bigint", nullable: false),
                    SHA256 = table.Column<string>(type: "char(64)", unicode: false, fixedLength: true, maxLength: 64, nullable: false),
                    WIDTH = table.Column<int>(type: "int", nullable: true),
                    HEIGHT = table.Column<int>(type: "int", nullable: true),
                    DURATION_IN_SECONDS = table.Column<double>(type: "float", nullable: true),
                    HAS_AUDIO = table.Column<bool>(type: "bit", nullable: true),
                    UPLOADED_BY_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UPLOADED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    STATUS = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ATTACHED_AT = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FILES_STORED_FILES", x => x.ID);
                    table.CheckConstraint("CK_FILES_STORED_FILES_SIZE_IN_BYTES", "[SIZE_IN_BYTES] > 0");
                    table.ForeignKey(
                        name: "FK_FILES_STORED_FILES_IDENTITY_USERS_UPLOADED_BY_ID",
                        column: x => x.UPLOADED_BY_ID,
                        principalTable: "IDENTITY_USERS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FILES_STORED_FILES_STATUS_UPLOADED_AT",
                table: "FILES_STORED_FILES",
                columns: new[] { "STATUS", "UPLOADED_AT" });

            migrationBuilder.CreateIndex(
                name: "IX_FILES_STORED_FILES_STORAGE_PATH",
                table: "FILES_STORED_FILES",
                column: "STORAGE_PATH",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FILES_STORED_FILES_UPLOADED_BY_ID_SHA256",
                table: "FILES_STORED_FILES",
                columns: new[] { "UPLOADED_BY_ID", "SHA256" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FILES_STORED_FILES");
        }
    }
}
