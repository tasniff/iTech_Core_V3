using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace iTech.Data.Migrations
{
    public partial class ClientTicketStatuses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClientTicketStatuses",
                columns: table => new
                {
                    ClientTicketStatusId = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(nullable: false),
                    Disabled = table.Column<bool>(nullable: false),
                    TicketStatusTypeId = table.Column<int>(nullable: false),
                    Name = table.Column<string>(maxLength: 50, nullable: false),
                    Notes = table.Column<string>(maxLength: 255, nullable: true),
                    Order = table.Column<int>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateModified = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientTicketStatuses", x => x.ClientTicketStatusId);
                    table.ForeignKey(
                        name: "FK_ClientTicketStatuses_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "ClientId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientTicketStatuses_TicketStatusTypes_TicketStatusTypeId",
                        column: x => x.TicketStatusTypeId,
                        principalTable: "TicketStatusTypes",
                        principalColumn: "TicketStatusTypeId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketStatuses_ClientId",
                table: "ClientTicketStatuses",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientTicketStatuses_TicketStatusTypeId",
                table: "ClientTicketStatuses",
                column: "TicketStatusTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClientTicketStatuses");
        }
    }
}
