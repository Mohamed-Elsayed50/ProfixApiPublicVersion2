using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProfixApi.Migrations
{
    /// <inheritdoc />
    public partial class addingtechstatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "Technicians",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "Technicians");
        }
    }
}
