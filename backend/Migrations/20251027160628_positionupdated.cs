using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class positionupdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Position_Height",
                table: "Widgets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Position_Rotation",
                table: "Widgets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Position_Width",
                table: "Widgets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Position_ZIndex",
                table: "Widgets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Position_Height",
                table: "Widgets");

            migrationBuilder.DropColumn(
                name: "Position_Rotation",
                table: "Widgets");

            migrationBuilder.DropColumn(
                name: "Position_Width",
                table: "Widgets");

            migrationBuilder.DropColumn(
                name: "Position_ZIndex",
                table: "Widgets");
        }
    }
}
