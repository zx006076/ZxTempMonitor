using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TempMonitor.Migrations
{
    /// <inheritdoc />
    public partial class AddAlarmRecordTableAndChangePointRestrictDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_T_ModbusPoint_T_Device_DeviceId",
                table: "T_ModbusPoint");

            migrationBuilder.DropForeignKey(
                name: "FK_T_TemperatureRecord_T_Device_DeviceId",
                table: "T_TemperatureRecord");

            migrationBuilder.CreateTable(
                name: "T_AlarmRecord",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DeviceId = table.Column<int>(type: "INTEGER", nullable: false),
                    AlarmType = table.Column<int>(type: "INTEGER", nullable: false),
                    Temperature = table.Column<float>(type: "REAL", nullable: false),
                    AlarmTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_AlarmRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_T_AlarmRecord_T_Device_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "T_Device",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_AlarmRecord_AlarmTime",
                table: "T_AlarmRecord",
                column: "AlarmTime");

            migrationBuilder.CreateIndex(
                name: "IX_T_AlarmRecord_DeviceId_AlarmType",
                table: "T_AlarmRecord",
                columns: new[] { "DeviceId", "AlarmType" });

            migrationBuilder.AddForeignKey(
                name: "FK_T_ModbusPoint_T_Device_DeviceId",
                table: "T_ModbusPoint",
                column: "DeviceId",
                principalTable: "T_Device",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_T_TemperatureRecord_T_Device_DeviceId",
                table: "T_TemperatureRecord",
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

            migrationBuilder.DropForeignKey(
                name: "FK_T_TemperatureRecord_T_Device_DeviceId",
                table: "T_TemperatureRecord");

            migrationBuilder.DropTable(
                name: "T_AlarmRecord");

            migrationBuilder.AddForeignKey(
                name: "FK_T_ModbusPoint_T_Device_DeviceId",
                table: "T_ModbusPoint",
                column: "DeviceId",
                principalTable: "T_Device",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_T_TemperatureRecord_T_Device_DeviceId",
                table: "T_TemperatureRecord",
                column: "DeviceId",
                principalTable: "T_Device",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
