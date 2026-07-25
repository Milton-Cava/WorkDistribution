using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkItemService.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignedUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedUser",
                table: "WorkItems");

            migrationBuilder.AddColumn<int>(
                name: "AssignedUserId",
                table: "WorkItems",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedUserId",
                table: "WorkItems");

            migrationBuilder.AddColumn<string>(
                name: "AssignedUser",
                table: "WorkItems",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
