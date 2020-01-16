using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientTicketCreatorUserId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatorUserId",
                table: "ClientTickets",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientTickets_CreatorUserId",
                table: "ClientTickets",
                column: "CreatorUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTickets_AspNetUsers_CreatorUserId",
                table: "ClientTickets",
                column: "CreatorUserId",
                principalTable: "AspNetUsers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientTickets_AspNetUsers_CreatorUserId",
                table: "ClientTickets");

            migrationBuilder.DropIndex(
                name: "IX_ClientTickets_CreatorUserId",
                table: "ClientTickets");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "ClientTickets");
        }
    }
}
