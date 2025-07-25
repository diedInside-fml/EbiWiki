using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EbiWiki5.Migrations
{
    /// <inheritdoc />
    public partial class SystemTopicIsActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isActive",
                table: "Topics",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isActive",
                table: "Systems",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isActive",
                table: "Topics");

            migrationBuilder.DropColumn(
                name: "isActive",
                table: "Systems");
        }
    }
}
