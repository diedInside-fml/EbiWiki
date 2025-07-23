using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EbiWiki5.Migrations
{
    /// <inheritdoc />
    public partial class AllContextTablesReviseAgainAgain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Topics_UserAccounts_UpdatedById",
                table: "Topics");

            migrationBuilder.RenameColumn(
                name: "UpdatedById",
                table: "Topics",
                newName: "UpdatedByUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Topics_UpdatedById",
                table: "Topics",
                newName: "IX_Topics_UpdatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Topics_UserAccounts_UpdatedByUserId",
                table: "Topics",
                column: "UpdatedByUserId",
                principalTable: "UserAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Topics_UserAccounts_UpdatedByUserId",
                table: "Topics");

            migrationBuilder.RenameColumn(
                name: "UpdatedByUserId",
                table: "Topics",
                newName: "UpdatedById");

            migrationBuilder.RenameIndex(
                name: "IX_Topics_UpdatedByUserId",
                table: "Topics",
                newName: "IX_Topics_UpdatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Topics_UserAccounts_UpdatedById",
                table: "Topics",
                column: "UpdatedById",
                principalTable: "UserAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
