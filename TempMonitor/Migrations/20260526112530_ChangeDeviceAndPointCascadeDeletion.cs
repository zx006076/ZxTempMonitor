using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TempMonitor.Migrations
{
    /// <inheritdoc />
    public partial class ChangeDeviceAndPointCascadeDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_T_ModbusPoint_T_Device_DeviceId",
                table: "T_ModbusPoint");

            migrationBuilder.AddForeignKey(
                name: "FK_T_ModbusPoint_T_Device_DeviceId",
                table: "T_ModbusPoint",
                column: "DeviceId",
                principalTable: "T_Device",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_T_ModbusPoint_T_Device_DeviceId",
                table: "T_ModbusPoint");

            migrationBuilder.AddForeignKey(
                name: "FK_T_ModbusPoint_T_Device_DeviceId",
                table: "T_ModbusPoint",
                column: "DeviceId",
                principalTable: "T_Device",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
