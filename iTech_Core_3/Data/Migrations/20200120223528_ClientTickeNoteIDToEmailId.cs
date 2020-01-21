using Microsoft.EntityFrameworkCore.Migrations;

namespace iTech.Data.Migrations
{
    public partial class ClientTickeNoteIDToEmailId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientTicketEmails",
                table: "ClientTicketEmails");

            migrationBuilder.DropColumn(
                name: "ClientTicketNoteId",
                table: "ClientTicketEmails");

            migrationBuilder.AddColumn<int>(
                name: "ClientTicketEmailId",
                table: "ClientTicketEmails",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientTicketEmails",
                table: "ClientTicketEmails",
                column: "ClientTicketEmailId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ClientTicketEmails",
                table: "ClientTicketEmails");

            migrationBuilder.DropColumn(
                name: "ClientTicketEmailId",
                table: "ClientTicketEmails");

            migrationBuilder.AddColumn<int>(
                name: "ClientTicketNoteId",
                table: "ClientTicketEmails",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClientTicketEmails",
                table: "ClientTicketEmails",
                column: "ClientTicketNoteId");
        }
    }
}
