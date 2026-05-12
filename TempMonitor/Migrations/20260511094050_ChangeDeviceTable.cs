using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TempMonitor.Migrations
{
    /// <inheritdoc />
    public partial class ChangeDeviceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_T_Device_Address",
                table: "T_Device");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "T_Device");

            migrationBuilder.AddColumn<string>(
                name: "PortName",
                table: "T_Device",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<byte>(
                name: "SlaveId",
                table: "T_Device",
                type: "INTEGER",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateIndex(
                name: "IX_T_Device_PortName_SlaveId",
                table: "T_Device",
                columns: new[] { "PortName", "SlaveId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_T_Device_PortName_SlaveId",
                table: "T_Device");

            migrationBuilder.DropColumn(
                name: "PortName",
                table: "T_Device");

            migrationBuilder.DropColumn(
                name: "SlaveId",
                table: "T_Device");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "T_Device",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_T_Device_Address",
                table: "T_Device",
                column: "Address",
                unique: true);
        }
    }
}
