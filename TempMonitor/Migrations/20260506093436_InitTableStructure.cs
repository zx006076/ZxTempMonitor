using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TempMonitor.Migrations
{
    /// <inheritdoc />
    public partial class InitTableStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_Device",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DeviceName = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsOnline = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_Device", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "T_TemperatureRecord",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DeviceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Temperature = table.Column<double>(type: "REAL", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_TemperatureRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_T_TemperatureRecord_T_Device_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "T_Device",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_Device_Address",
                table: "T_Device",
                column: "Address",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_T_Device_CreatedTime",
                table: "T_Device",
                column: "CreatedTime");

            migrationBuilder.CreateIndex(
                name: "IX_T_Device_IsOnline",
                table: "T_Device",
                column: "IsOnline");

            migrationBuilder.CreateIndex(
                name: "IX_T_TemperatureRecord_DeviceId_Timestamp",
                table: "T_TemperatureRecord",
                columns: new[] { "DeviceId", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_T_TemperatureRecord_Timestamp",
                table: "T_TemperatureRecord",
                column: "Timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_TemperatureRecord");

            migrationBuilder.DropTable(
                name: "T_Device");
        }
    }
}
