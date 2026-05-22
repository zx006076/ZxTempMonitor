using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TempMonitor.Migrations
{
    /// <inheritdoc />
    public partial class DeleteIsOnlineColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_T_Device_IsOnline",
                table: "T_Device");

            migrationBuilder.DropColumn(
                name: "IsOnline",
                table: "T_Device");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOnline",
                table: "T_Device",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_T_Device_IsOnline",
                table: "T_Device",
                column: "IsOnline");
        }
    }
}
