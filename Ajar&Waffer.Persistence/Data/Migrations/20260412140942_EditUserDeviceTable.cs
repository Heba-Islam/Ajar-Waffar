using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ajar_Waffer.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class EditUserDeviceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "userDevices",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "userDevices");
        }
    }
}
