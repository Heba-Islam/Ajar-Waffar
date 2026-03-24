using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ajar_Waffer.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class addedTheAverageRateProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AverageRate",
                table: "Items",
                type: "decimal(3,2)",
                precision: 3,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AverageRate",
                table: "Items");
        }
    }
}
