using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LedgerSync.Migrations
{
    /// <inheritdoc />
    public partial class AddShiftVarianceFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CashSales",
                table: "Shifts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DigitalSales",
                table: "Shifts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Variance",
                table: "Shifts",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VarianceReason",
                table: "Shifts",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CashSales",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "DigitalSales",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "Variance",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "VarianceReason",
                table: "Shifts");
        }
    }
}
