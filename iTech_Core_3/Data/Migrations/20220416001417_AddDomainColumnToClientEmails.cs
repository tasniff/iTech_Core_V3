using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace iTech.Data.Migrations
{
    public partial class AddDomainColumnToClientEmails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Domain",
                table: "ClientTicketEmails",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Domain",
                table: "ClientTicketEmails");
        }
    }
}
