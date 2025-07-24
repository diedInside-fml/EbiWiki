using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EbiWiki5.Migrations
{
    /// <inheritdoc />
    public partial class PagesMissingTopic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pages_Topics_TopicID",
                table: "Pages");

            migrationBuilder.AlterColumn<int>(
                name: "TopicID",
                table: "Pages",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Pages_Topics_TopicID",
                table: "Pages",
                column: "TopicID",
                principalTable: "Topics",
                principalColumn: "TopicID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pages_Topics_TopicID",
                table: "Pages");

            migrationBuilder.AlterColumn<int>(
                name: "TopicID",
                table: "Pages",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Pages_Topics_TopicID",
                table: "Pages",
                column: "TopicID",
                principalTable: "Topics",
                principalColumn: "TopicID");
        }
    }
}
