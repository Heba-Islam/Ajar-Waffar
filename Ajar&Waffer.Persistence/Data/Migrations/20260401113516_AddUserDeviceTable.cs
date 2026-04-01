using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ajar_Waffer.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserDeviceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserDevice_Users_UserId",
                table: "UserDevice");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserDevice",
                table: "UserDevice");

            migrationBuilder.RenameTable(
                name: "UserDevice",
                newName: "userDevices");

            migrationBuilder.RenameIndex(
                name: "IX_UserDevice_UserId_LastSeenAt",
                table: "userDevices",
                newName: "IX_userDevices_UserId_LastSeenAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_userDevices",
                table: "userDevices",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_userDevices_Users_UserId",
                table: "userDevices",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_userDevices_Users_UserId",
                table: "userDevices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_userDevices",
                table: "userDevices");

            migrationBuilder.RenameTable(
                name: "userDevices",
                newName: "UserDevice");

            migrationBuilder.RenameIndex(
                name: "IX_userDevices_UserId_LastSeenAt",
                table: "UserDevice",
                newName: "IX_UserDevice_UserId_LastSeenAt");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserDevice",
                table: "UserDevice",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserDevice_Users_UserId",
                table: "UserDevice",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
