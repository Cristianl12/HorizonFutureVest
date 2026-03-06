using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HorizonFutureVest.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixMacroIndicatorDecimals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MaxExpected",
                table: "MacroIndicators",
                type: "decimal(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MinExpected",
                table: "MacroIndicators",
                type: "decimal(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxExpected",
                table: "MacroIndicators");

            migrationBuilder.DropColumn(
                name: "MinExpected",
                table: "MacroIndicators");
        }
    }
}
