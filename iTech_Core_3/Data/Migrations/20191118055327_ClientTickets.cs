using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace iTech.Data.Migrations
{
    public partial class ClientTickets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientTickets",
                columns: table => new
                {
                    ClientTicketId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(nullable: false),
                    ClientTicketStatusId = table.Column<int>(nullable: false),
                    IssueDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(maxLength: 78, nullable: false),
                    Note = table.Column<string>(nullable: true),
                    DateClosed = table.Column<DateTime>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateModified = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientTickets", x => x.ClientTicketId);
                    table.ForeignKey(
                        name: "FK_ClientTickets_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "ClientId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientTickets_ClientTicketStatuses_ClientTicketStatusId",
                        column: x => x.ClientTicketStatusId,
                        principalTable: "ClientTicketStatuses",
                        principalColumn: "ClientTicketStatusId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientTickets_ClientId",
                table: "ClientTickets",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTickets_ClientTicketStatusId",
                table: "ClientTickets",
                column: "ClientTicketStatusId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientTickets");
        }
    }
}
