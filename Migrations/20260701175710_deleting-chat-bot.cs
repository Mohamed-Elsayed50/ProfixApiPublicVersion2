using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProfixApi.Migrations
{
    /// <inheritdoc />
    public partial class deletingchatbot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatMessageAI");

            migrationBuilder.DropTable(
                name: "ChatAI");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChatAI",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatAI", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatAI_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ChatMessageAI",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChatId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessageAI", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessageAI_ChatAI_ChatId",
                        column: x => x.ChatId,
                        principalTable: "ChatAI",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChatAI_UserId",
                table: "ChatAI",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessageAI_ChatId",
                table: "ChatMessageAI",
                column: "ChatId");
        }
    }
}
