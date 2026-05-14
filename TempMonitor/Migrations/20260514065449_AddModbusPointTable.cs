using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TempMonitor.Migrations
{
    /// <inheritdoc />
    public partial class AddModbusPointTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_ModbusPoint",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DeviceId = table.Column<int>(type: "INTEGER", nullable: false),
                    PointName = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Address = table.Column<ushort>(type: "INTEGER", nullable: false),
                    RegisterType = table.Column<int>(type: "INTEGER", nullable: false),
                    DataType = table.Column<int>(type: "INTEGER", nullable: false),
                    IsEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    Unit = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_ModbusPoint", x => x.Id);
                    table.ForeignKey(
                        name: "FK_T_ModbusPoint_T_Device_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "T_Device",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_ModbusPoint_DeviceId",
                table: "T_ModbusPoint",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_T_ModbusPoint_DeviceId_Address",
                table: "T_ModbusPoint",
                columns: new[] { "DeviceId", "Address" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_ModbusPoint");
        }
    }
}
