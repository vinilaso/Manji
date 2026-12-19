using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manji.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class AddAccessRequestTokenHashIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TOKEN_HASH",
                table: "IDENTITY_ACCESS_REQUESTS",
                type: "char(64)",
                unicode: false,
                fixedLength: true,
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_IDENTITY_ACCESS_REQUESTS_TOKEN_HASH",
                table: "IDENTITY_ACCESS_REQUESTS",
                column: "TOKEN_HASH",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IDENTITY_ACCESS_REQUESTS_TOKEN_HASH",
                table: "IDENTITY_ACCESS_REQUESTS");

            migrationBuilder.AlterColumn<string>(
                name: "TOKEN_HASH",
                table: "IDENTITY_ACCESS_REQUESTS",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(64)",
                oldUnicode: false,
                oldFixedLength: true,
                oldMaxLength: 64);
        }
    }
}
