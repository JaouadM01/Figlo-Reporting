using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddWidgetDiscriminator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WidgetType",
                table: "Widgets",
                type: "TEXT",
                maxLength: 21,
                nullable: false,
                defaultValue: ""
            );

            // Backfill: voorbeeld mapping op basis van Type/SubType
            migrationBuilder.Sql(
                @"
        UPDATE Widgets
        SET WidgetType = CASE
            WHEN [Type] = 0 AND SubType = 0 THEN 'ClientDataWidget'
            WHEN [Type] = 0 AND SubType = 1 THEN 'GreetingWidget'
            WHEN [Type] = 0 AND SubType = 2 THEN 'CustomTextWidget'
            WHEN [Type] = 1 AND SubType = 0 THEN 'LogoWidget'
            WHEN [Type] = 1 AND SubType = 1 THEN 'ImgWidget'
            WHEN [Type] = 2 AND SubType = 1 THEN 'RecommendationWidget'
            WHEN [Type] = 3 AND SubType = 3 THEN 'BudgetOverviewWidget'
            WHEN [Type] = 3 AND SubType = 4 THEN 'YearlyOverview'
            WHEN [Type] = 4 AND SubType = 0 THEN 'TableOfContentsWidget'
            ELSE 'Widget'
        END;
    "
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "WidgetType", table: "Widgets");
        }
    }
}
