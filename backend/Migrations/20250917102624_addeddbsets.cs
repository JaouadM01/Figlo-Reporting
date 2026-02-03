using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class addeddbsets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Section_Templates_TemplateId",
                table: "Section");

            migrationBuilder.DropForeignKey(
                name: "FK_Widget_Position_PositionId",
                table: "Widget");

            migrationBuilder.DropForeignKey(
                name: "FK_Widget_Section_SectionId",
                table: "Widget");

            migrationBuilder.DropTable(
                name: "Position");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Widget",
                table: "Widget");

            migrationBuilder.DropIndex(
                name: "IX_Widget_PositionId",
                table: "Widget");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Section",
                table: "Section");

            migrationBuilder.DropColumn(
                name: "ImportFromJson",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "PositionId",
                table: "Widget");

            migrationBuilder.RenameTable(
                name: "Widget",
                newName: "Widgets");

            migrationBuilder.RenameTable(
                name: "Section",
                newName: "Sections");

            migrationBuilder.RenameIndex(
                name: "IX_Widget_SectionId",
                table: "Widgets",
                newName: "IX_Widgets_SectionId");

            migrationBuilder.RenameIndex(
                name: "IX_Section_TemplateId",
                table: "Sections",
                newName: "IX_Sections_TemplateId");

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                table: "Widgets",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Position_X",
                table: "Widgets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Position_Y",
                table: "Widgets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "TemplateId",
                table: "Sections",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Widgets",
                table: "Widgets",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sections",
                table: "Sections",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sections_Templates_TemplateId",
                table: "Sections",
                column: "TemplateId",
                principalTable: "Templates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Widgets_Sections_SectionId",
                table: "Widgets",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sections_Templates_TemplateId",
                table: "Sections");

            migrationBuilder.DropForeignKey(
                name: "FK_Widgets_Sections_SectionId",
                table: "Widgets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Widgets",
                table: "Widgets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sections",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "Position_X",
                table: "Widgets");

            migrationBuilder.DropColumn(
                name: "Position_Y",
                table: "Widgets");

            migrationBuilder.RenameTable(
                name: "Widgets",
                newName: "Widget");

            migrationBuilder.RenameTable(
                name: "Sections",
                newName: "Section");

            migrationBuilder.RenameIndex(
                name: "IX_Widgets_SectionId",
                table: "Widget",
                newName: "IX_Widget_SectionId");

            migrationBuilder.RenameIndex(
                name: "IX_Sections_TemplateId",
                table: "Section",
                newName: "IX_Section_TemplateId");

            migrationBuilder.AddColumn<string>(
                name: "ImportFromJson",
                table: "Templates",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                table: "Widget",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AddColumn<Guid>(
                name: "PositionId",
                table: "Widget",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "TemplateId",
                table: "Section",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "TEXT");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Widget",
                table: "Widget",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Section",
                table: "Section",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Position",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    x = table.Column<int>(type: "INTEGER", nullable: false),
                    y = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Position", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Widget_PositionId",
                table: "Widget",
                column: "PositionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Section_Templates_TemplateId",
                table: "Section",
                column: "TemplateId",
                principalTable: "Templates",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Widget_Position_PositionId",
                table: "Widget",
                column: "PositionId",
                principalTable: "Position",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Widget_Section_SectionId",
                table: "Widget",
                column: "SectionId",
                principalTable: "Section",
                principalColumn: "Id");
        }
    }
}
