using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddPageModelAndRemoveGenerateTemplatePreview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Widgets_Sections_SectionId",
                table: "Widgets");

            migrationBuilder.RenameColumn(
                name: "SectionId",
                table: "Widgets",
                newName: "PageId");

            migrationBuilder.RenameIndex(
                name: "IX_Widgets_SectionId",
                table: "Widgets",
                newName: "IX_Widgets_PageId");

            migrationBuilder.CreateTable(
                name: "Page",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PageNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    SectionId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Page", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Page_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Page_SectionId",
                table: "Page",
                column: "SectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Widgets_Page_PageId",
                table: "Widgets",
                column: "PageId",
                principalTable: "Page",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Widgets_Page_PageId",
                table: "Widgets");

            migrationBuilder.DropTable(
                name: "Page");

            migrationBuilder.RenameColumn(
                name: "PageId",
                table: "Widgets",
                newName: "SectionId");

            migrationBuilder.RenameIndex(
                name: "IX_Widgets_PageId",
                table: "Widgets",
                newName: "IX_Widgets_SectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Widgets_Sections_SectionId",
                table: "Widgets",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
