using Microsoft.EntityFrameworkCore.Migrations;

namespace ITAutomationRequestMgt.Data.Migrations
{
    public partial class applicationtype : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "ApplicationRequests",
                newName: "RequestType");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationType",
                table: "ApplicationRequests",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApplicationType",
                table: "ApplicationRequests");

            migrationBuilder.RenameColumn(
                name: "RequestType",
                table: "ApplicationRequests",
                newName: "Type");
        }
    }
}
