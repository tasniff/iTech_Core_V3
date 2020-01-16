using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientTicketNoteCreatorUserId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNotes_AspNetUsers_UserId",
                table: "ClientTicketNotes");

            migrationBuilder.DropIndex(
                name: "IX_ClientTicketNotes_UserId",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ClientTicketNotes");

            migrationBuilder.AddColumn<string>(
                name: "CreatorUserId",
                table: "ClientTicketNotes",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketNotes_CreatorUserId",
                table: "ClientTicketNotes",
                column: "CreatorUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNotes_AspNetUsers_CreatorUserId",
                table: "ClientTicketNotes",
                column: "CreatorUserId",
                principalTable: "AspNetUsers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientTicketNotes_AspNetUsers_CreatorUserId",
                table: "ClientTicketNotes");

            migrationBuilder.DropIndex(
                name: "IX_ClientTicketNotes_CreatorUserId",
                table: "ClientTicketNotes");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "ClientTicketNotes");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "ClientTicketNotes",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketNotes_UserId",
                table: "ClientTicketNotes",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientTicketNotes_AspNetUsers_UserId",
                table: "ClientTicketNotes",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
