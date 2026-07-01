using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProfixApi.Migrations;

/// <inheritdoc />
public partial class init22 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Category",
            table: "ServiceRequests");

        migrationBuilder.DropColumn(
            name: "Image",
            table: "ServiceRequests");

        migrationBuilder.RenameColumn(
            name: "Location",
            table: "ServiceRequests",
            newName: "ImagePath");

        migrationBuilder.AlterColumn<int>(
            name: "Status",
            table: "ServiceRequests",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AddColumn<double>(
            name: "Latitude",
            table: "ServiceRequests",
            type: "float",
            nullable: true);

        migrationBuilder.AddColumn<double>(
            name: "Longitude",
            table: "ServiceRequests",
            type: "float",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TechnicianTypeId",
            table: "ServiceRequests",
            type: "nvarchar(450)",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequests_TechnicianTypeId",
            table: "ServiceRequests",
            column: "TechnicianTypeId");

        migrationBuilder.AddForeignKey(
            name: "FK_ServiceRequests_TechnicianTypes_TechnicianTypeId",
            table: "ServiceRequests",
            column: "TechnicianTypeId",
            principalTable: "TechnicianTypes",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ServiceRequests_TechnicianTypes_TechnicianTypeId",
            table: "ServiceRequests");

        migrationBuilder.DropIndex(
            name: "IX_ServiceRequests_TechnicianTypeId",
            table: "ServiceRequests");

        migrationBuilder.DropColumn(
            name: "Latitude",
            table: "ServiceRequests");

        migrationBuilder.DropColumn(
            name: "Longitude",
            table: "ServiceRequests");

        migrationBuilder.DropColumn(
            name: "TechnicianTypeId",
            table: "ServiceRequests");

        migrationBuilder.RenameColumn(
            name: "ImagePath",
            table: "ServiceRequests",
            newName: "Location");

        migrationBuilder.AlterColumn<string>(
            name: "Status",
            table: "ServiceRequests",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddColumn<string>(
            name: "Category",
            table: "ServiceRequests",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Image",
            table: "ServiceRequests",
            type: "nvarchar(max)",
            nullable: true);
    }
}
