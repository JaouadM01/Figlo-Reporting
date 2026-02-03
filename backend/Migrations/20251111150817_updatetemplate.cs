using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class updatetemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Position_Rotation",
                table: "Widgets");

            migrationBuilder.AddColumn<string>(
                name: "PreviewHtml",
                table: "Widgets",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomCss",
                table: "Templates",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PreviewHtml",
                table: "Widgets");

            migrationBuilder.DropColumn(
                name: "CustomCss",
                table: "Templates");

            migrationBuilder.AddColumn<int>(
                name: "Position_Rotation",
                table: "Widgets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
