using Microsoft.EntityFrameworkCore.Migrations;

namespace ITAutomationRequestMgt.Data.Migrations
{
    public partial class newfeilds : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "FunctionId",
                table: "ApplicationRequests",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "LocationId",
                table: "ApplicationRequests",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "LocationName",
                table: "ApplicationRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FunctionId",
                table: "ApplicationRequests");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "ApplicationRequests");

            migrationBuilder.DropColumn(
                name: "LocationName",
                table: "ApplicationRequests");
        }
    }
}
